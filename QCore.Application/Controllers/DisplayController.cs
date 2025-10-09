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
        public async Task<QCoreDisplayVideoUploadResultDto> UploadVideo([Required] List<IFormFile> files)
        {
            var uploadDto = new QCoreDisplayVideoUploadDto { Files = files };
            var result = await _displayMgr.UploadVideoAsync(
                uploadDto,
                ValidateVideoFile,
                GetMediaPath,
                SanitizeFileName
            );

            // Notify all displays via SignalR
            if (result.Success)
            {
                var videoUrls = result.UploadedVideos.Select(v => v.FullUrl).ToList();
                await _hubContext.Clients.All.VideosUpdated(videoUrls);
            }

            return result;
        }

        [HttpDelete("DeleteVideo")]
        [Authorize]
        public async Task<QCoreDisplayVideoDeleteResultDto> DeleteVideo([Required] string filename)
        {
            var deleteDto = new QCoreDisplayVideoDeleteDto { Filename = filename };
            return await _displayMgr.DeleteVideoAsync(deleteDto, GetMediaPath);
        }

        [HttpGet("GetCurrentVideo")]
        [Authorize]
        public async Task<QCoreDisplayCurrentVideoDto> GetCurrentVideo()
        {
            return await _displayMgr.GetCurrentVideoAsync(GetMediaPath);
        }

        [HttpGet("ListVideos")]
        [Authorize]
        public async Task<QCoreDisplayVideoListResultDto> ListVideos()
        {
            return await _displayMgr.ListVideosAsync(GetMediaPath);
        }


        [NonAction]
        public string? ValidateVideoFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return "No file uploaded or file is empty";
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
                return "File must be a video (MP4, WebM, MOV, AVI, etc.)";
            }

            return null;
        }

        [NonAction]
        public string GetMediaPath()
        {
            var configPath = _configuration["FrontendMediaPath"];
            if (!string.IsNullOrEmpty(configPath))
            {
                return configPath;
            }

            return @"C:\inetpub\backend\media\display-videos\";
        }

        [NonAction]
        public string SanitizeFileName(string fileName)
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

    }
}