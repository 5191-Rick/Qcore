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
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.Infrastructure.Filters;


namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisplayController : ControllerBase
    {
        private readonly IQCoreDisplayMgr _displayMgr;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IJwtTokenMgr _jwtTokenMgr;
        private readonly INodaClock _clock;
        private readonly IHubContext<DisplayHub, IDisplayHub> _hubContext;

        public DisplayController(IQCoreDisplayMgr displayMgr, IMapper mapper, INodaClock clock, IQCoreAuditMgr auditMgr, IJwtTokenMgr jwtTokenMgr,
            IWebHostEnvironment environment, IConfiguration configuration, IHubContext<DisplayHub, IDisplayHub> hubContext, IQCoreUserMgr userMgr)
        {
            _displayMgr = displayMgr;
            _mapper = mapper;
            _environment = environment;
            _configuration = configuration;
            _hubContext = hubContext;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
            _auditMgr = auditMgr;
            _clock = clock;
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
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<List<QCoreDisplayDto>> GetList()
        {
            List<Display> displays = await _displayMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreDisplayDto>>(displays);
            return dtoList;
        }

        [HttpPost("Create")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreDisplayDto> Create(QCoreDisplayCreateDto data)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, QCoreDisplayCreateDto>(WebAudit.CreateInstance("Attempting to create new display...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            Display display = await _displayMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreDisplayDto>(WebAudit.CreateInstance("Display is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreDisplayDto> Edit([FromBody] QCoreDisplayEditDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, QCoreDisplayEditDto>(WebAudit.CreateInstance("Attempting to edit display...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            Display oldDisplay = await _displayMgr.GetAsync(data.Guid);
            var oldDisplayDto = _mapper.Map<QCoreDisplayDto>(oldDisplay);

            Display display = await _displayMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreDisplayDto>(WebAudit.CreateInstance($"Display of GUID {display.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldDisplayDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete display of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var displayToBeDeleted = await _displayMgr.GetAsync(guid);
            var displayDeleted =  await _displayMgr.DeleteAsync(guid);
            var dto = _mapper.Map<QCoreDisplayDto>(displayToBeDeleted);

            if (displayDeleted)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreDisplayDto>(WebAudit.CreateInstance("Display has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return displayDeleted;
        }

        [HttpGet("GetQueues")]
        [DisplayActionFilter]
        [DisplayActionEnableSwagger]
        [AllowAnonymous]
        public async Task<List<QCoreQueueDto>> GetQueues()
        {
            var display = await GetDisplayViaHeaderAsync();
            var queues = await _displayMgr.GetQueuesAsync(display.Guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpGet("GetMissedQueues")]
        [DisplayActionFilter]
        [DisplayActionEnableSwagger]
        [AllowAnonymous]
        public async Task<List<QCoreQueueDto>> GetMissedQueues()
        {
            var display = await GetDisplayViaHeaderAsync();
            var queues = await _displayMgr.GetMissedQueuesAsync(display.Guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpPost("GenerateJwtToken")]
        [AllowAnonymous]
        [DisplayCodeFilter]
        [DisplayCodeEnableSwagger]

        public async Task<ActionResult<string>> GenerateJwtToken()
        {
            var display = HttpContext.Items["display"] as Display;

            if (display == null)
            {
                return BadRequest("Invalid Display Code");
            }

            //await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, QCoreDisplayGenerateJwtDto>(WebAudit.CreateInstance($"Attempting to create jwt token for Display...", AuditTypeEnum.CreationData, _clock, display, KioskTypeEnum.EKiosk), dto);

            var claims = new List<Tuple<string, string>>
            {
                Tuple.Create("DisplayGuid", display.Guid.ToString())
            };

            var jwtStr = await _jwtTokenMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromDays(3660));

            //await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<KioskAudit, String>(KioskAudit.CreateInstance($"JWT Token Created for EKiosk of Guid {display.Guid}", AuditTypeEnum.Create, _clock, display, KioskTypeEnum.EKiosk), jwtStr);

            return jwtStr;
        }

        [HttpPost("UploadVideo")]
        [AllowAnonymous]
        [RequestSizeLimit(2000 * 1024 * 1024)]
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
        [AllowAnonymous]
        public async Task<QCoreDisplayVideoDeleteResultDto> DeleteVideo([Required] string filename)
        {
            var deleteDto = new QCoreDisplayVideoDeleteDto { Filename = filename };
            return await _displayMgr.DeleteVideoAsync(deleteDto, GetMediaPath);
        }

        [HttpGet("GetCurrentVideo")]
        [AllowAnonymous]
        public async Task<QCoreDisplayCurrentVideoDto> GetCurrentVideo()
        {
            return await _displayMgr.GetCurrentVideoAsync(GetMediaPath);
        }

        [HttpGet("ListVideos")]
        [AllowAnonymous]
        public async Task<QCoreDisplayVideoListResultDto> ListVideos()
        {
            return await _displayMgr.ListVideosAsync(GetMediaPath);
        }

        [NonAction]
        public async Task<Display> GetDisplayViaHeaderAsync()
        {
            var display = HttpContext.Items["display"] as Display;

            if (display == null)
            {
                throw new ArgumentException("Invalid Display");
            }

            return display;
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


        [NonAction]
        private async Task<User> GetContextUser()
        {
            var claims = HttpContext?.User?.Claims;
            if (claims == null)
                throw new ArgumentException("Claims is null!", nameof(claims));
            
            var idClaim = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (idClaim == null)
                throw new ArgumentException("Claims do not contain User Id!", nameof(claims));
            
            int id = int.Parse(idClaim.Value);
            return await _userMgr.GetAsync(id);
        }

    }
}