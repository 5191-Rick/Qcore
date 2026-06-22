using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Dto;
using QCore.QM.DTO.DataModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class KioskController : ControllerBase
    {
        private readonly IQCoreKioskMgr _kioskMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreUserMgr _userMgr;
        private readonly INodaClock _clock;

        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public KioskController(
                                        IQCoreKioskMgr kioskMgr, 
                                        IQCoreAuditMgr auditMgr, 
                                        IQCoreServiceMgr serviceMgr, 
                                        INodaClock clock,
                                        IMapper mapper, 
                                        IQCoreUserMgr userMgr,
                                        IHubContext<KioskHub, IKioskHub> kioskHub)
        {
            _kioskMgr = kioskMgr;
            _auditMgr = auditMgr;
            _serviceMgr = serviceMgr;
            _clock = clock;
            _mapper = mapper;
            _kioskHub = kioskHub;
            _userMgr = userMgr;
        }

        [HttpGet("Get/{guid}")]
        [AllowAnonymous]
        [Authorize]
        public async Task<QCoreKioskDto> Get(Guid guid)
        {
            Kiosk kiosk = await _kioskMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            return dto;
        }

        [HttpGet("GetServiceList/{guid}")]
        [AllowAnonymous]
        [Authorize]
        public async Task<List<QCoreServiceCompactForKioskDto>> GetQueueList(Guid guid)
        {
            List<Service> serviceList = await _kioskMgr.GetServiceListAsync(guid);
            var dto = _mapper.Map<List<QCoreServiceCompactForKioskDto>>(serviceList);

            await _auditMgr.RecordActivityAuditAndSaveAsync<KioskAudit>(KioskAudit.CreateInstance("Kiosk retrieved service list", AuditTypeEnum.Access, _clock, await _kioskMgr.GetAsync(guid), KioskTypeEnum.PhysicalKiosk));

            return dto;
        }

        [HttpGet("GetList")]
        [Authorize]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        public async Task<List<QCoreKioskDto>> GetList()
        {
            List<Kiosk> servicePoint = await _kioskMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreKioskDto>>(servicePoint);

            return dtoList;
        }

        [HttpPost("Create")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreKioskDto> Create(QCoreKioskCreateDto data)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, QCoreKioskCreateDto>(WebAudit.CreateInstance("Attempting to create new kiosk...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            Kiosk kiosk = await _kioskMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreKioskDto>(WebAudit.CreateInstance("Kiosk is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        public async Task<QCoreKioskDto> Edit([FromBody] QCoreKioskEditDto data)
        {

            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, QCoreKioskEditDto>(WebAudit.CreateInstance("Attempting to edit service point...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var oldEntity = await _kioskMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<QCoreKioskDto>(oldEntity);

            Kiosk kiosk = await _kioskMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreKioskDto>(WebAudit.CreateInstance($"Kiosk of GUID {kiosk.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete service point of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var entityToBeDeleted = await _kioskMgr.GetAsync(guid);
            var entityDeleted =  await _kioskMgr.DeleteAsync(guid);
            var dto = _mapper.Map<QCoreKioskDto>(entityToBeDeleted);

            if (entityDeleted)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreKioskDto>(WebAudit.CreateInstance("Kiosk has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return entityDeleted;
        }


        [HttpPost("CreateQueue")]
        [AllowAnonymous]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]KioskCreateQueueDto input)
        {
            var kiosk = await _kioskMgr.GetAsync(input.KioskGuid);
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, KioskCreateQueueDto>(KioskAudit.CreateInstance($"Attempting to create new queue at kiosk...", AuditTypeEnum.CreationData, _clock, kiosk, KioskTypeEnum.PhysicalKiosk), input);

            var queue = await _kioskMgr.CreateQueueAsync(input.KioskGuid, input.ServiceGuid, string.Empty);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordCreatedActivityAuditAsync<KioskAudit, QCoreQueueDto>(KioskAudit.CreateInstance($"Kiosk created queue.", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.PhysicalKiosk), dto);

            return Ok(dto);
        }

        [HttpGet("GetQueuePosition/{queueNumber}")]
        [AllowAnonymous]
        public async Task<ActionResult<QCoreQueuePositionDto>> GetQueuePosition(string queueNumber)
        {
            try
            {
                var queuePosition = await _kioskMgr.GetQueuePositionAsync(queueNumber);
                return Ok(queuePosition);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving queue position" });
            }
        }

        [HttpGet("GetCurrentKioskMedia/{kioskGuid:guid}")]
        [AllowAnonymous]
        public async Task<QCoreCurrentMediaDto> GetCurrentKioskMedia([Required] Guid kioskGuid)
        {
            return await _kioskMgr.GetCurrentKioskMediaAsync(kioskGuid);
        }

        [HttpPut("AssignVideo")]
        [AllowAnonymous]
        public async Task AssignVideo([Required][FromBody] QCoreMediaKioskAssignVideoDto dto)
        {
            await _kioskMgr.AssignVideoAsync(dto.KioskGuid, dto.VideoGuid);
            await _kioskHub.Clients.All.KioskMediaUpdated();

        }

        [HttpPut("AssignImages")]
        [AllowAnonymous]
        public async Task AssignImages([Required][FromBody] QCoreMediaKioskAssignImageDto dto)
        {
            await _kioskMgr.AssignImagesAsync(dto.KioskGuid, dto.ImageGuids);
            await _kioskHub.Clients.All.KioskMediaUpdated();

        }

        [HttpDelete("ClearMedia/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> ClearMedia(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to clear media of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var kioskToBeCleared = await _kioskMgr.GetAsync(guid);
            var mediaCleared = await _kioskMgr.ClearMediaAsync(guid);
            var dto = _mapper.Map<QCoreKioskDto>(kioskToBeCleared);
            if (mediaCleared)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreKioskDto>(WebAudit.CreateInstance("Kiosk media has been cleared.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return mediaCleared;
        }

        [HttpGet("GetSecretKey")]
        [AllowAnonymous]
        [KioskCodeFilter]
        public async Task<ActionResult<QCoreKioskSecretKeyResponseDto>> GetSecretKey([FromHeader(Name = KioskCodeFilter.HeaderName)] string header)
        {
            try
            {
                var kiosk = await GetKioskViaHeaderAsync();

                var secretKey = kiosk.SecretKey.ToString();
                var guid = kiosk.Guid;

                return Ok(new QCoreKioskSecretKeyResponseDto
                {
                    SecretKey = secretKey,
                    KioskGuid = guid
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the secret key" });
            }
        }

        [NonAction]
        public async Task UpdateKioskSignalRHubs(Service service)
        {
            await _kioskHub.Clients.All.ServiceWaitingNumChanged(service.Guid.ToString(), 
                                                                 await _serviceMgr.GetWaitingQueuesCountAsync(service));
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

        [NonAction]
        public async Task<Kiosk> GetKioskViaHeaderAsync()
        {
            var kiosk = HttpContext.Items["Kiosk"] as Kiosk;

            if (kiosk == null)
            {
                throw new ArgumentException("Invalid EKiosk");
            }

            return kiosk;
        }
    }
}

