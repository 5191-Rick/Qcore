using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;
using System.Security.Claims;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class GreeterController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IQCoreGreeterMgr _greeterMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueStatusMgr _queueStatusMgr;
        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public GreeterController(IMapper mapper, 
                                IQCoreAuditMgr auditMgr, 
                                IQCoreServiceMgr serviceMgr, 
                                INodaClock clock, 
                                IQCoreUserMgr userMgr, 
                                IQCoreGreeterMgr greeterMgr, 
                                IQCoreQueueStatusMgr queueStatusMgr,    
                                IHubContext<DisplayHub, IDisplayHub> displayHub, 
                                IHubContext<KioskHub, IKioskHub> kioskHub
                                )
        {
            _mapper = mapper;
            _auditMgr = auditMgr;
            _clock = clock;
            _userMgr = userMgr;
            _greeterMgr = greeterMgr;
            _queueStatusMgr = queueStatusMgr;
            _serviceMgr = serviceMgr;
            _kioskHub = kioskHub;
            _displayHub = displayHub;
        }


        [HttpPost("CreateQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Greeter)]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]GreeterCreateQueueDto input)
        {
            var user = await GetContextUser();
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, GreeterCreateQueueDto>(WebAudit.CreateInstance($"Attempting to create new queue with Greeter...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Greeter, user), input);

            var queue = await _greeterMgr.CreateQueueAsync(input.ServiceGuid, input.Remarks, user);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueCreated(queue.QueueNumber);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreQueueDto>(WebAudit.CreateInstance("Queue is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Greeter, await GetContextUser()), dto);

            return Ok(dto);
        }

        [HttpGet("GetQueueList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Greeter)]
        public async Task<ActionResult<List<QCoreQueueDto>>> GetQueueList(string queueNumberFilter = "")
        {
            var queueList = await _greeterMgr.GetQueueListAsync(queueNumberFilter);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return Ok(dto);
        }

        [HttpGet("GetServiceList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Greeter)]
        public async Task<ActionResult<List<QCoreServiceDto>>> GetServiceList()
        {
            List<Service> services = await _serviceMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServiceDto>>(services);

            return dtoList;
        }

        [HttpGet("GetQueueStatuses")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Greeter)]
        public async Task<ActionResult<List<QueueStatusDto>>> GetQueueStatuses()
        {
            List<QueueStatus> queueStatuses = await _queueStatusMgr.GetListAsync();

            var dtoList = _mapper.Map<List<QueueStatusDto>>(queueStatuses);

            return dtoList;
        }

        [HttpPost("EditQueueRemarks")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Greeter)]
        public async Task<ActionResult<QCoreQueueDto>> EditQueueRemarks([FromBody]GreeterEditQueueRemarksDto input)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, GreeterEditQueueRemarksDto>(WebAudit.CreateInstance($"Attempting to edit remarks for a queue at greeter...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Greeter, await GetContextUser()), input);

            var user = await GetContextUser();

            var queue = await _greeterMgr.EditQueueRemarksAsync(input.QueueGuid, input.Remarks, user);
            var oldDto = _mapper.Map<QCoreQueueDto>(queue);

            if (queue == null)
            {
                return BadRequest("Unable to edit queue remarks");
            }

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreQueueDto>(WebAudit.CreateInstance("Queue's remark has been modified.", AuditTypeEnum.Modify, _clock, ModuleEnum.Greeter, await GetContextUser()), oldDto, dto);

            return Ok(dto);
        }

        [NonAction]
        public async Task UpdateKioskSignalRHubs(Service? service)
        {
            if (service != null)
                await _kioskHub.Clients.All.ServiceWaitingNumChanged(service.Guid.ToString(), 
                                                                    await _serviceMgr.GetWaitingQueuesCountAsync(service));
        }


        [NonAction]
        private async Task<User> GetContextUser()
        {
            var claims = HttpContext?.User?.Claims;

            if (claims == null)
                throw new ArgumentException("Claims is null!", nameof(claims));

            var idClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (idClaim == null)
                throw new ArgumentException("Claims do not contain User Id!", nameof(claims));
            int id = int.Parse(idClaim.Value);

            return await _userMgr.GetAsync(id);
        }
    }
}

