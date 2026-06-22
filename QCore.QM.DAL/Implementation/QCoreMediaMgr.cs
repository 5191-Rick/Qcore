using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.Common.Helper;
using QCore.QM.Common.QM.Helper;
using QCore.QM.Common.QM.Options;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreMediaMgr : IQCoreMediaMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreDisplayMgr> _logger;
        private readonly INodaClock _clock;
        private readonly MediaOptions _media;
      

        public QCoreMediaMgr(QCoreContext context, ILogger<QCoreDisplayMgr> logger,
            IQCoreDisplayMgr displayMgr, IOptions<MediaOptions> mediaOptions, IQCoreAuditMgr auditMgr, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _media = mediaOptions.Value;
        }

        public async Task<QCoreMediaUploadResultDto> UploadMediaAsync(QCoreMediaUploadDto dto)
        {
            Directory.CreateDirectory(_media.PhysicalPath);

            var existingCount = Directory.GetFiles(_media.PhysicalPath).Length;
            if ((existingCount + dto.Files.Count) > _media.MaxMediaAllowed)
            {
                return new QCoreMediaUploadResultDto
                {
                    Success = false,
                    Error = $"Max {_media.MaxMediaAllowed} media files allowed"
                };
            }

            var uploaded = new List<QCoreMediaInfoDto>();

            foreach (var file in dto.Files)
            {
                var errorVideo = ValidateVideoFile(file);
                var errorImage = ValidateImageFile(file);
                if (errorVideo != null && errorImage != null)
                {
                    _logger.LogWarning("File validation failed: {Error}", errorVideo);
                    _logger.LogWarning("File validation failed: {Error}", errorImage);
                    continue;
                }

                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    var stringValue = System.Text.Encoding.UTF8.GetString(stream.ToArray());
                    var hash = HelperFunctions.SHA256_Hash(stringValue);


                    var safeName = SanitizeFileName(Path.GetFileNameWithoutExtension(file.FileName));
                    var fileName = $"{safeName}_{DateTime.UtcNow:yyyyMMddHHmmssfff}{Path.GetExtension(file.FileName)}";
                    var path = Path.Combine(_media.PhysicalPath, fileName);

                    await using var fs = new FileStream(path, FileMode.Create);
                    await file.CopyToAsync(fs);

                    var newMedia = new Media
                    {
                        Guid = Guid.NewGuid(),
                        Filename = fileName,
                        Extension = Path.GetExtension(fileName),
                        Filesize = file.Length,
                        UploadTimestampUTC = _clock.Now,
                        Hash = hash,
                        IsDeleted = false,
                        MediaTypeId = (int)(errorVideo == null ? MediaTypeEnum.Video : MediaTypeEnum.Image)
                    };

                    uploaded.Add(new QCoreMediaInfoDto
                    {
                        Guid = newMedia.Guid,
                        Filename = fileName,
                        Size = new FileInfo(path).Length,
                        UploadTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                        WebPath = $"{_media.RequestPath}/{fileName}",
                        FullUrl = _media.GetMediaUrl(fileName),
                        Priority = 0,
                        
                    });

                    _context.Add(newMedia);
                    _context.SaveChanges();
                }

            }

            return new QCoreMediaUploadResultDto
            {
                Success = uploaded.Any(),
                UploadedMedia = uploaded,
                Message = $"{uploaded.Count} media(s) uploaded"
            };
        }

        public virtual async Task<QCoreMediaDeleteResultDto> DeleteMediaAsync(QCoreMediaDeleteDto data)
        {
            if (data.MediaGuid == Guid.Empty)
                return new QCoreMediaDeleteResultDto { Success = false, Error = "Valid media GUID required" };

            var media = await _context.Medias
                .Include(m => m.Kiosks)
                .Include(m => m.Displays)
                .AsTracking()
                .FirstOrDefaultAsync(m => m.Guid == data.MediaGuid && !m.IsDeleted);

            if (media == null)
                return new QCoreMediaDeleteResultDto { Success = false, Error = "Media record not found" };

            var physicalPath = _media.PhysicalPath;
            string? matchedFilePath = null;

            if (Directory.Exists(physicalPath))
            {
                foreach (var filePath in Directory.GetFiles(physicalPath))
                {
                    using var stream = new MemoryStream();
                    await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    await fs.CopyToAsync(stream);
                    var fileHash = HelperFunctions.SHA256_Hash(
                        System.Text.Encoding.UTF8.GetString(stream.ToArray()));

                    if (fileHash == media.Hash)
                    {
                        matchedFilePath = filePath;
                        break;
                    }
                }
            }

            if (matchedFilePath != null)
            {
                File.Delete(matchedFilePath);
                _logger.LogInformation(
                    "Physical file deleted via hash match: {FilePath} (Media Guid: {Guid})",
                    matchedFilePath, data.MediaGuid);
            }
            else
            {
                _logger.LogWarning(
                    "No file matched hash for media {Guid}, proceeding with DB soft-delete only",
                    data.MediaGuid);
            }

            if (media.Kiosks.Count > 0)
            {
                _logger.LogInformation("Removing media {Guid} from {Count} kiosk(s)", data.MediaGuid, media.Kiosks.Count);
                media.Kiosks.Clear();
            }

            if (media.Displays.Count > 0)
            {
                _logger.LogInformation("Removing media {Guid} from {Count} display(s)", data.MediaGuid, media.Displays.Count);
                media.Displays.Clear();
            }

            media.IsDeleted = true;

            _context.Update(media);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Media record soft-deleted: {Filename} (Guid: {Guid})", media.Filename, data.MediaGuid);

            return new QCoreMediaDeleteResultDto
            {
                Success = true,
                Message = $"'{media.Filename}' deleted successfully"
            };
        }

        public async Task<QCoreDisplayMediaListResultDto> ListVideosAsync()
        {
            var videoTypeId = (int)MediaTypeEnum.Video;

            var dbRecords = await _context.Medias
                .Where(m => !m.IsDeleted && m.MediaTypeId == videoTypeId)
                .OrderByDescending(m => m.UploadTimestampUTC)
                .ToListAsync();

            var files = dbRecords
                .Where(m => File.Exists(Path.Combine(_media.PhysicalPath, m.Filename)))
                .Select(m => new QCoreMediaInfoDto
                {
                    Guid = m.Guid,
                    Filename = m.Filename,
                    Size = m.Filesize,
                    UploadTime = m.UploadTimestampUTC.ToString(),
                    WebPath = $"{_media.RequestPath}/{m.Filename}",
                    FullUrl = _media.GetMediaUrl(m.Filename)
                })
                .ToList();

            return new QCoreDisplayMediaListResultDto
            {
                Success = true,
                Files = files,
                MaxMediaAllowed = _media.MaxMediaAllowed,
                IsAtLimit = files.Count >= _media.MaxMediaAllowed
            };
        }

        public async Task<QCoreDisplayMediaListResultDto> ListImagesAsync()
        {
            var imageTypeId = (int)MediaTypeEnum.Image;

            var dbRecords = await _context.Medias
                .Where(m => !m.IsDeleted && m.MediaTypeId == imageTypeId)
                .OrderByDescending(m => m.UploadTimestampUTC)
                .ToListAsync();

            var files = dbRecords
                .Where(m => File.Exists(Path.Combine(_media.PhysicalPath, m.Filename)))
                .Select(m => new QCoreMediaInfoDto
                {
                    Guid = m.Guid,
                    Filename = m.Filename,
                    Size = m.Filesize,
                    UploadTime = m.UploadTimestampUTC.ToString(),
                    WebPath = $"{_media.RequestPath}/{m.Filename}",
                    FullUrl = _media.GetMediaUrl(m.Filename)
                })
                .ToList();

            return new QCoreDisplayMediaListResultDto
            {
                Success = true,
                Files = files,
                MaxMediaAllowed = _media.MaxMediaAllowed,
                IsAtLimit = files.Count >= _media.MaxMediaAllowed
            };
        }

       
        public async Task<Media> GetMediaAsync(Guid guid) 
        { 
            return await RetrieveMedia(guid);
        }

        protected virtual async Task<Media> RetrieveMedia(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveMediaHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Media> RetrieveMedia(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveMediaHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Media> RetrieveMediaHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Medias
                                        .Include(m => m.Displays).Where(d => !d.IsDeleted)
                                        .Include(m => m.Kiosks).Where(k => !k.IsDeleted)
                                        .Include(m => m.MediaType).Where(j => !j.IsDeleted)
                                        .Where(m => !m.IsDeleted)
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var media = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if (media == null)
            {
                var errorMsg = $"Unable to find media with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if (throwIfDeleted && media.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted media of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return media;

        }

        private string? ValidateVideoFile(IFormFile file)
        {
            const long maxSize = 2000 * 1024 * 1024; // 2GB
            var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".mkv" };

            if (file.Length == 0)
                return "File is empty";

            if (file.Length > maxSize)
                return $"File exceeds maximum size of {maxSize / (1024 * 1024)}MB";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return $"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}";

            return null;
        }

        private string? ValidateImageFile(IFormFile file)
        {
            const long maxSize = 2000 * 1024 * 1024; // 2GB
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

            if (file.Length == 0)
                return "File is empty";

            if (file.Length > maxSize)
                return $"File exceeds maximum size of {maxSize / (1024 * 1024)}MB";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return $"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}";

            return null;
        }

        private string SanitizeFileName(string fileName)
        {
            // Remove invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            // Remove extra spaces and trim
            sanitized = Regex.Replace(sanitized, @"\s+", "_").Trim();

            // Limit length
            if (sanitized.Length > 50)
                sanitized = sanitized.Substring(0, 50);

            return sanitized;
        }
    }
}

