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
    [Produces("application/json")]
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
        [AllowAnonymous]
        public async Task<List<QCoreQueueDto>> GetQueues([FromHeader(Name = DisplayActionFilter.HeaderName)]string header)
        {
            var display = await GetDisplayViaHeaderAsync();
            var queues = await _displayMgr.GetQueuesAsync(display.Guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpGet("GetMarquee")]
        [DisplayActionFilter]
        [AllowAnonymous]
        public async Task<string> GetMarquee([FromHeader(Name = DisplayActionFilter.HeaderName)]string header)
        {
            var display = await GetDisplayViaHeaderAsync();
            return display.Marquee;
        }

        [HttpGet("GetMissedQueues")]
        [DisplayActionFilter]
        [AllowAnonymous]
        public async Task<List<QCoreQueueDto>> GetMissedQueues([FromHeader(Name = DisplayActionFilter.HeaderName)]string header)
        {
            var display = await GetDisplayViaHeaderAsync();
            var queues = await _displayMgr.GetMissedQueuesAsync(display.Guid);
            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpGet("GetCurrentDisplayMedia/{displayGuid:guid}")]
        [AllowAnonymous]
        public async Task<QCoreCurrentMediaDto> GetCurrentDisplayMedia([Required] Guid displayGuid)
        {
            return await _displayMgr.GetCurrentDisplayMediaAsync(displayGuid);
        }

        [HttpPut("AssignVideo")]
        [AllowAnonymous]
        public async Task AssignVideo([Required][FromBody] QCoreMediaDisplayAssignVideoDto dto)
        {
            await _displayMgr.AssignVideoAsync(dto.DisplayGuid, dto.VideoGuid);
            await _hubContext.Clients.All.DisplayMediaUpdated();
        }

        [HttpPut("AssignImages")]
        [AllowAnonymous]
        public async Task AssignImages([Required][FromBody] QCoreMediaDisplayAssignImageDto dto)
        {
            await _displayMgr.AssignImagesAsync(dto.DisplayGuid, dto.ImageGuids);
            await _hubContext.Clients.All.DisplayMediaUpdated();

        }

        [HttpDelete("ClearMedia/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> ClearMedia(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to clear media of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var displayToBeCleared = await _displayMgr.GetAsync(guid);
            var mediaCleared = await _displayMgr.ClearMediaAsync(guid);
            var dto = _mapper.Map<QCoreDisplayDto>(displayToBeCleared);
            if (mediaCleared)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreDisplayDto>(WebAudit.CreateInstance("Display media has been cleared.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return mediaCleared;
        }


        [HttpPost("GenerateJwtToken")]
        [AllowAnonymous]
        [DisplayCodeFilter]

        public async Task<ActionResult<string>> GenerateJwtToken([FromHeader(Name = DisplayCodeFilter.HeaderName)]string header)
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