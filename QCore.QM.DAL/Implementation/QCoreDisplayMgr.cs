using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Text.RegularExpressions;
using QCore.QM.Common.QM.Options;
using Microsoft.Extensions.Options;
using QCore.QM.Common.QM.Helper;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreDisplayMgr : IQCoreDisplayMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreDisplayMgr> _logger;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly MediaOptions _media;


        private readonly int _queueNumToRetrieve = 50;
        private readonly int _missedQueueNumToRetrieve = 30;
      

        public QCoreDisplayMgr(QCoreContext context, ILogger<QCoreDisplayMgr> logger,
            IQCoreServicePointMgr servicePointMgr, IOptions<MediaOptions> mediaOptions, IQCoreAuditMgr auditMgr, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _servicePointMgr = servicePointMgr;
            _auditMgr = auditMgr;
            _clock = clock;
            _media = mediaOptions.Value;
        }

        public async Task<Display> GetDisplayViaCode(string code)
        {
            var kiosk = await _context.Displays
                                        .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                                .ThenInclude(s => s.Queues)
                                        .Where(d => d.Code != null && d.Code != "" && !d.IsDeleted)
                                        .SingleOrDefaultAsync(k => k.Code == code);

            if(kiosk == null)
            {
                var errorMsg = $"Unable to find Display with code of {code} ";
                throw new ArgumentException(errorMsg, nameof(code));
            }

            return kiosk;
        }

        public async Task<Display> GetAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid);
            return display;
        }

        public async Task<Display> GetAsync(int id)
        {
            var display = await RetrieveDisplay(id);
            return display;
        }

        public async Task<List<Display>> GetListAsync()
        {
            return await _context.Displays
                                    .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                        .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                    .Where(d => !d.IsDeleted)
                                    .ToListAsync();
        }

        public virtual async Task<Display> CreateAsync(QCoreDisplayCreateDto data)
        {
            var servicePointList = await RetrieveMappedServicePoints(data.MappedServicePointsGuidList);

            var newDisplay = new Display
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                ServicePoints = servicePointList,
                Code = data.Code.Trim(),
                Marquee = data.Marquee.Trim()
            };
            await ValidateDisplayBeforeUpdateInsert(newDisplay);

            var entity = await _context.Displays.AddAsync(newDisplay);


            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<Display> EditAsync(QCoreDisplayEditDto data)
        {
            var display = await RetrieveDisplay(data.Guid, asTrackable: true);

            display.Name = data.Name.Trim();
            display.Code = data.Code.Trim();
            display.Marquee = data.Marquee.Trim();

            display.ServicePoints = await RetrieveMappedServicePoints(data.MappedServicePointsGuidList);

            await ValidateDisplayBeforeUpdateInsert(display);

            var entity = _context.Displays.Update(display);

            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<List<Queue>> GetQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);

            var servicePointList = display.ServicePoints;

            List<Queue> queues = new List<Queue>();

            foreach (ServicePoint servicePoint in servicePointList)
            {
                //Retrieve queues currently being served by mapped service points
                var servingQueue = await _servicePointMgr.GetServingQueueAsync(servicePoint);

                if(servingQueue != null)
                    queues.Add(servingQueue);
            }

            queues = queues.OrderByDescending(q => q.ServingTimeUTC).ToList();

            /*
            //Use this to retrieve queues of specific statuses from services mapped to service points
            var mappedServices = await GetMappedServiceSet(display);
            var mappedNonWaitingQueues = await GetMappedQueuesSetFromServices(mappedServices);
            */

            return queues;
        }

        public virtual async Task<List<Queue>> GetMissedQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);
            var mappedServices = await GetMappedServiceSet(display);
            var mappedMissedQueues = await GetMappedMissedQueuesSet(mappedServices);

            return mappedMissedQueues;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid, asTrackable: true);

            display.IsDeleted = true;
            _context.Displays.Update(display);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }



        public async Task<QCoreDisplayVideoUploadResultDto> UploadVideoAsync(QCoreDisplayVideoUploadDto dto)
        {
            Directory.CreateDirectory(_media.PhysicalPath);

            var existingCount = Directory.GetFiles(_media.PhysicalPath).Length;
            if (existingCount + dto.Files.Count > _media.MaxVideoFilesToKeep)
            {
                return new QCoreDisplayVideoUploadResultDto
                {
                    Success = false,
                    Error = $"Max {_media.MaxVideoFilesToKeep} videos allowed"
                };
            }

            var uploaded = new List<QCoreDisplayVideoInfoDto>();

            foreach (var file in dto.Files)
            {
                //Call internal method instead of Func parameter
                var error = ValidateVideoFile(file);
                if (error != null)
                {
                    _logger.LogWarning("File validation failed: {Error}", error);
                    continue;
                }

                //Call internal method instead of Func parameter
                var safeName = SanitizeFileName(Path.GetFileNameWithoutExtension(file.FileName));
                var fileName = $"{safeName}_{DateTime.UtcNow:yyyyMMddHHmmssfff}{Path.GetExtension(file.FileName)}";
                var path = Path.Combine(_media.PhysicalPath, fileName);

                await using var fs = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(fs);

                uploaded.Add(new QCoreDisplayVideoInfoDto
                {
                    Filename = fileName,
                    Size = new FileInfo(path).Length,
                    UploadTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                    WebPath = $"{_media.RequestPath}/{fileName}",
                    FullUrl = _media.GetMediaUrl(fileName) // ✅ Use helper method
                });
            }

            return new QCoreDisplayVideoUploadResultDto
            {
                Success = uploaded.Any(),
                UploadedVideos = uploaded,
                Message = $"{uploaded.Count} video(s) uploaded"
            };
        }

        public Task<QCoreDisplayVideoListResultDto> ListVideosAsync()
        {
            if (!Directory.Exists(_media.PhysicalPath))
            {
                return Task.FromResult(new QCoreDisplayVideoListResultDto
                {
                    Success = true,
                    MaxVideosAllowed = _media.MaxVideoFilesToKeep
                });
            }

            var files = Directory.GetFiles(_media.PhysicalPath)
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTimeUtc)
                .Select(f => new QCoreDisplayVideoInfoDto
                {
                    Filename = f.Name,
                    Size = f.Length,
                    UploadTime = f.CreationTimeUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                    WebPath = $"{_media.RequestPath}/{f.Name}",
                    FullUrl = $"{_media.BaseUrl}{_media.RequestPath}/{f.Name}"
                })
                .ToList();

            return Task.FromResult(new QCoreDisplayVideoListResultDto
            {
                Success = true,
                Files = files,
                MaxVideosAllowed = _media.MaxVideoFilesToKeep,
                IsAtLimit = files.Count >= _media.MaxVideoFilesToKeep
            });
        }


        public virtual async Task<QCoreDisplayVideoDeleteResultDto> DeleteVideoAsync(QCoreDisplayVideoDeleteDto data)
        {
            if (string.IsNullOrEmpty(data.Filename))
            {
                return new QCoreDisplayVideoDeleteResultDto
                {
                    Success = false,
                    Error = "Filename parameter required"
                };
            }

            // ✅ Use _media.PhysicalPath directly
            var filePath = Path.Combine(_media.PhysicalPath, data.Filename);

            if (!File.Exists(filePath))
            {
                return new QCoreDisplayVideoDeleteResultDto
                {
                    Success = false,
                    Error = "File not found"
                };
            }

            File.Delete(filePath);

            _logger.LogInformation("Video deleted successfully: {FileName}", data.Filename);

            return new QCoreDisplayVideoDeleteResultDto
            {
                Success = true,
                Message = $"Video '{data.Filename}' deleted successfully from server"
            };
        }

        public Task<QCoreDisplayCurrentVideoDto> GetCurrentVideoAsync()
        {
            if (!Directory.Exists(_media.PhysicalPath))
            {
                return Task.FromResult(new QCoreDisplayCurrentVideoDto
                {
                    Success = true,
                    HasVideo = false
                });
            }

            var latestFile = Directory.GetFiles(_media.PhysicalPath)
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTimeUtc)
                .FirstOrDefault();

            if (latestFile == null)
            {
                return Task.FromResult(new QCoreDisplayCurrentVideoDto
                {
                    Success = true,
                    HasVideo = false
                });
            }

            return Task.FromResult(new QCoreDisplayCurrentVideoDto
            {
                Success = true,
                HasVideo = true,
                Filename = latestFile.Name,
                UploadTime = latestFile.CreationTimeUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                FullUrl = $"{_media.BaseUrl}{_media.RequestPath}/{latestFile.Name}"
            });
        }

        protected virtual async Task<List<Database.ServicePoint>> RetrieveMappedServicePoints(List<Guid> mappedServicePointsGuidList)
        {
            List<Database.ServicePoint> servicePointList = await _context.ServicePoints
                                                                            .Include(sp => sp.Services.Where(s => !s.IsDeleted))
                                                                            .AsTracking()
                                                                            .Where(s => mappedServicePointsGuidList.Contains(s.Guid) && !s.IsDeleted).ToListAsync();

            if (servicePointList.Count != mappedServicePointsGuidList.Count)
            {
                var differenceSet = mappedServicePointsGuidList.ExceptBy(servicePointList.Select(sp => sp.Guid), (guid) => guid);

                throw new ArgumentException($"Unable to find mapped service points with GUIDs {{{String.Join(",", differenceSet)}}}");
            }

            return servicePointList;
        }

        protected virtual async Task ValidateDisplayBeforeUpdateInsert(Display display)
        {
            if(display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {display.Guid}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.Displays.AnyAsync(d => d.Name == display.Name &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for display: {display.Name}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            if (display.Code.IsNullOrEmpty())
            {
                var errorMsg = $"Invalid code for display: {display.Code}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            //Try to find duplicate code in the system if not null/empty
            bool duplicateCodeFound = await _context.Displays.AnyAsync(d => d.Code == display.Code &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateCodeFound)
            {
                var errorMsg = $"Duplicate code found in database for display: {display.Code}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }
        }

        protected virtual async Task<Display> RetrieveDisplay(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Display> RetrieveDisplay(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Display> RetrieveDisplayHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Displays
                                        .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                                .ThenInclude(s => s.Queues)
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var display = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if(display == null)
            {
                var errorMsg = $"Unable to find display with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return display;

        }


        protected virtual async Task<HashSet<Service>> GetMappedServiceSet(Display display)
        {
            //Sort queues by creation time
            HashSet<Service> serviceSet = new HashSet<Service>();
            foreach (var servicePoint in display.ServicePoints)
            {
                if (servicePoint.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                serviceSet.UnionWith(servicePoint.Services);
            }

            return serviceSet;
        }




        protected virtual async Task<List<Queue>> GetMappedQueuesSetFromServices(HashSet<Service> services)
        {
            //Sort queues by creation time
            SortedSet<Queue> queueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.ServingTimeUTC, rhs.ServingTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                int[] releventQueueStatusArr =[(int)QueueStatusEnum.Serving,
                                              ];

                queueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && releventQueueStatusArr.Contains(q.StatusId)));
            }

            //Load data that should appear
            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.CurrentServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.Take(_queueNumToRetrieve).ToList();
        }

        protected virtual async Task<List<Queue>> GetMappedMissedQueuesSet(HashSet<Service> services)
        {
            //Sort queues by creation time
            SortedSet<Queue> missQueueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.EndTimeUTC, rhs.EndTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                missQueueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Missed));
            }

            //Load data that should appear
            foreach (var queue in missQueueSet)
            {
                await _context.Entry(queue).Reference(q => q.CurrentServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return missQueueSet.Take(_missedQueueNumToRetrieve).ToList();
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

