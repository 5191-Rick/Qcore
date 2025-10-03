using AutoMapper;
using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisplayController : ControllerBase
    {
        private readonly QCoreContext _context;
        private readonly IQCoreDisplayMgr _displayMgr;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<DisplayHub, IDisplayHub> _hubContext;

        public DisplayController(QCoreContext context, IQCoreDisplayMgr displayMgr, IMapper mapper,
            IWebHostEnvironment environment, IConfiguration configuration, IHubContext<DisplayHub, IDisplayHub> hubContext)
        {
            _context = context;
            _displayMgr = displayMgr;
            _mapper = mapper;
            _environment = environment;
            _configuration = configuration;
            _hubContext = hubContext;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreDisplayDto> Get(Guid guid)
        {
            Display display = await _displayMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreDisplayDto>(display);
            return dto;
        }

        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreDisplayDto>> GetList()
        {
            List<Display> displays = await _displayMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreDisplayDto>>(displays);
            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<QCoreDisplayDto> Create(QCoreDisplayCreateDto data)
        {
            Display display = await _displayMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);
            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<QCoreDisplayDto> Edit([FromBody] QCoreDisplayEditDto data)
        {
            Display display = await _displayMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);
            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            return await _displayMgr.DeleteAsync(guid);
        }

        [HttpGet("GetQueues")]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetQueues(Guid guid)
        {
            var queues = await _displayMgr.GetQueuesAsync(guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpGet("GetMissedQueues")]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetMissedQueues(Guid guid)
        {
            var queues = await _displayMgr.GetMissedQueuesAsync(guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

       
        [HttpPost("UploadVideo")]
        [Authorize]
        [RequestSizeLimit(1000 * 1024 * 1024)] 
        public async Task<IActionResult> UploadVideo([Required] IFormFile file)
        {
            try
            {
                
                var validationResult = ValidateVideoFile(file);
                if (validationResult != null)
                {
                    return BadRequest(validationResult);
                }

                var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
                var extension = Path.GetExtension(file.FileName);
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var safeFileName = SanitizeFileName(originalFileName);
                var newFileName = $"{safeFileName}_{timestamp}{extension}";

               //frontend path 
                var frontendMediaDir = GetFrontendMediaPath();

                // Create directory if it doesn't exist
                if (!Directory.Exists(frontendMediaDir))
                {
                    Directory.CreateDirectory(frontendMediaDir);
                }

                var filePath = Path.Combine(frontendMediaDir, newFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await CleanupOldFilesAsync(frontendMediaDir, 10);

                // Get frontend base URL
                var frontendBaseUrl = _configuration["FrontendBaseUrl"] ?? "http://localhost";
                var fullUrl= $"{frontendBaseUrl}/media/display-videos/{newFileName}";

                await _hubContext.Clients.All.VideoUpdated(fullUrl, newFileName);
                // Return success response
                return Ok(new
                {
                    success = true,
                    filename = newFileName,
                    webPath = $"/media/display-videos/{newFileName}",
                    fullUrl = $"{frontendBaseUrl}/media/display-videos/{newFileName}",
                    physicalPath = filePath,
                    fileSize = file.Length,
                    contentType = file.ContentType,
                    uploadTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    message = "Video uploaded to frontend server successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Upload failed: {ex.Message}" });
            }
        }

        [HttpDelete("DeleteVideo")]
        [Authorize]
        public async Task<IActionResult> DeleteVideo([Required] string filename)
        {
            try
            {
                if (string.IsNullOrEmpty(filename))
                {
                    return BadRequest(new { success = false, error = "Filename parameter required" });
                }

                // Get file path in frontend server
                var frontendMediaDir = GetFrontendMediaPath();
                var filePath = Path.Combine(frontendMediaDir, filename);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { success = false, error = "File not found" });
                }

                // Delete file
                System.IO.File.Delete(filePath);

                return Ok(new { success = true, message = $"Video '{filename}' deleted successfully from frontend server" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Delete failed: {ex.Message}" });
            }
        }
        [HttpGet("GetCurrentVideo")]
        [Authorize]
        public IActionResult GetCurrentVideo()
        {
            try
            {
                var frontendMediaDir = GetFrontendMediaPath();

                if (!Directory.Exists(frontendMediaDir))
                    return Ok(new { success = true, hasVideo = false });

                // Get the most recent video file
                var latestFile = Directory.GetFiles(frontendMediaDir, "*.*")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .FirstOrDefault();

                if (latestFile == null)
                    return Ok(new { success = true, hasVideo = false });

                var frontendBaseUrl = _configuration["FrontendBaseUrl"] ?? "http://localhost";

                return Ok(new
                {
                    success = true,
                    hasVideo = true,
                    filename = latestFile.Name,
                    fullUrl = $"{frontendBaseUrl}/media/display-videos/{latestFile.Name}",
                    uploadTime = latestFile.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }

        private object? ValidateVideoFile(IFormFile file)
        {
            if (file == null || file.Length == 0)


            {
                return new { success = false, error = "No file uploaded or file is empty" };
            }

            var allowedMimeTypes = new[]
            {
                "video/mp4", "video/webm", "video/mov", "video/avi",
                "video/quicktime", "video/x-msvideo", "video/mpeg"
            };

            var isValidVideo = allowedMimeTypes.Any(mimeType =>
                file.ContentType.StartsWith(mimeType, StringComparison.OrdinalIgnoreCase)) ||
                file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);

            if (!isValidVideo)
            {
                return new { success = false, error = "File must be a video (MP4, WebM, MOV, AVI, etc.)" };
            }

            if (file.Length > 1000 * 1024 * 1024)
            {
                return new { success = false, error = "File size exceeds 1GB limit" };
            }

            return null;
        }

        private string GetFrontendMediaPath()
        {
          
            var configPath = _configuration["FrontendMediaPath"];
            if (!string.IsNullOrEmpty(configPath))
            {
                return configPath;
            }

            return @"C:\inetpub\frontend\media\display-videos\";
        }

        private string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "video";

            var invalidChars = Path.GetInvalidFileNameChars().Concat(Path.GetInvalidPathChars()).ToArray();
            foreach (var c in invalidChars)
            {
                fileName = fileName.Replace(c, '_');
            }

            // Remove multiple underscores and trim
            fileName = System.Text.RegularExpressions.Regex.Replace(fileName, "_+", "_").Trim('_');

            return string.IsNullOrEmpty(fileName) ? "video" : fileName;
        }

        private async Task CleanupOldFilesAsync(string directory, int keepCount)
        {
            try
            {
                var files = Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly)
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .ToArray();

                if (files.Length > keepCount)
                {
                    var filesToDelete = files.Skip(keepCount);
                    foreach (var file in filesToDelete)
                    {
                        try
                        {
                            file.Delete();
                        }
                        catch (Exception ex)
                        {
                           
                            Console.WriteLine($"Failed to delete old file {file.Name}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the upload
                Console.WriteLine($"Cleanup failed: {ex.Message}");
            }
        }

    }
}

