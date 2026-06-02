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
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;
using System.Security.Claims;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ServicePointController : ControllerBase
    {
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly INodaClock _clock;

        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;
        private readonly IHubContext<ETicketHub, IETicketHub> _eTicketHub;
        private readonly ILogger<ServicePointController> _logger;

        public ServicePointController( 
                                        IQCoreServicePointMgr servicePointMgr, 
                                        IQCoreServiceMgr serviceMgr, 
                                        IQCoreUserMgr userMgr, 
                                        IMapper mapper, 
                                        IQCoreAuditMgr auditMgr, 
                                        INodaClock clock,
                                        IQCoreQueueMgr queueMgr,
                                        IHubContext<DisplayHub, IDisplayHub> displayHub, 
                                        IHubContext<KioskHub, IKioskHub> kioskHub, 
                                        IHubContext<ETicketHub, IETicketHub > eTicketHub,
                                        ILogger<ServicePointController> logger)
        {
            _servicePointMgr = servicePointMgr;
            _serviceMgr = serviceMgr;
            _mapper = mapper;
            _displayHub = displayHub;
            _kioskHub = kioskHub;
            _eTicketHub= eTicketHub;
            _userMgr = userMgr;
            _queueMgr = queueMgr;
            _logger = logger;
            _auditMgr = auditMgr;
            _clock = clock;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreServicePointDto> Get(Guid guid)
        {
            ServicePoint servicePoint = await _servicePointMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreServicePointDto>(servicePoint);

            return dto;
        }

        [HttpGet("GetQueueList/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetQueueList(Guid guid, int pageNum = 1, int pageSize = 10)
        {
            ValidatePaginationNumbers(pageNum, pageSize);

            List<Queue> queueList = await _servicePointMgr.GetQueueListAsync(guid);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return dto;
        }

        [HttpGet("GetStoredQueueList/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetStoredQueueList(Guid guid)
        {
            List<Queue> queueList = await _servicePointMgr.GetStoredQueueListAsync(guid);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return dto;
        }

        [HttpGet("GetMissQueueList/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetMissQueueList(Guid guid)
        {
            List<Queue> queueList = await _servicePointMgr.GetMissQueueListAsync(guid);
           
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);
            return dto;
        }


        [HttpGet("GetEndedQueueList/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetEndedQueueList(Guid guid)
        {
            List<Queue> queueList = await _servicePointMgr.GetEndedQueueListAsync(guid);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return dto;
        }

        [HttpGet("GetServiceList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<List<QCoreServiceDto>> GetServiceList()
        {
            List<Service> services = await _serviceMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServiceDto>>(services);

            return dtoList;
        }

        [HttpGet("GetList")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<List<QCoreServicePointDto>> GetList()
        {
            List<ServicePoint> servicePoint = await _servicePointMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServicePointDto>>(servicePoint);

            return dtoList;
        }

        [HttpPost("Create")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreServicePointDto> Create(QCoreServicePointCreateDto data)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, QCoreServicePointCreateDto>(WebAudit.CreateInstance("Attempting to create new service point...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            ServicePoint servicePoint = await _servicePointMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreServicePointDto>(servicePoint);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreServicePointDto>(WebAudit.CreateInstance("Display is created.", AuditTypeEnum.Create, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);

            return dto;
        }

        [HttpPut("Edit")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<QCoreServicePointDto> Edit([FromBody] QCoreServicePointEditDto data)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, QCoreServicePointEditDto>(WebAudit.CreateInstance("Attempting to edit service point...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.Configuration, await GetContextUser()), data);

            var oldEntity = await _servicePointMgr.GetAsync(data.Guid);
            var oldEntityDto = _mapper.Map<QCoreServicePointDto>(oldEntity);

            ServicePoint servicePoint = await _servicePointMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreServicePointDto>(servicePoint);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreServicePointDto>(WebAudit.CreateInstance($"Service Point of GUID {servicePoint.Guid} has been edited.", AuditTypeEnum.Modify, _clock, ModuleEnum.Configuration, await GetContextUser()), oldEntityDto, dto);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Configuration)]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to delete service point of GUID {guid}...", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()));

            var entityToBeDeleted = await _servicePointMgr.GetAsync(guid);
            var entityDeleted =  await _servicePointMgr.DeleteAsync(guid);
            var dto = _mapper.Map<QCoreServicePointDto>(entityToBeDeleted);

            if (entityDeleted)
            {
                await _auditMgr.RecordDeletedActivityAuditAndSaveAsync<WebAudit, QCoreServicePointDto>(WebAudit.CreateInstance("Service Point has been deleted.", AuditTypeEnum.Delete, _clock, ModuleEnum.Configuration, await GetContextUser()), dto);
            }

            return entityDeleted;
        }


        [HttpPost("CreateQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]ServicePointCreateQueueDto input)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, ServicePointCreateQueueDto>(WebAudit.CreateInstance($"Attempting to create new queue at service point...", AuditTypeEnum.CreationData, _clock, ModuleEnum.ServicePoint, await GetContextUser()), input);

            var user = await GetContextUser();

            var queue = await _servicePointMgr.CreateQueueAsync(input.ServicePointGuid, input.ServiceGuid, input.Remarks, user);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueCreated(queue.QueueNumber);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, QCoreQueueDto>(WebAudit.CreateInstance("Queue is created.", AuditTypeEnum.Create, _clock, ModuleEnum.ServicePoint, await GetContextUser()), dto);

            return Ok(dto);
        }

        [HttpPut("EditQueueRemarks")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> EditQueueRemarks([FromBody]ServicePointEditQueueRemarksQueueDto input)
        {
            await _auditMgr.RecordDataForModificationAuditAsyncAndSaveAsync<WebAudit, ServicePointEditQueueRemarksQueueDto>(WebAudit.CreateInstance($"Attempting to edit remarks for a queue at service point...", AuditTypeEnum.ModificationData, _clock, ModuleEnum.ServicePoint, await GetContextUser()), input);

            var user = await GetContextUser();

            var queue = await _servicePointMgr.EditQueueRemarksAsync(input.ServicePointGuid, input.QueueGuid, input.Remarks, user);
            var oldDto = _mapper.Map<QCoreQueueDto>(queue);

            if (queue == null)
            {
                return BadRequest("Unable to edit queue remarks");
            }

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordModifiedActivityAuditAndSaveAsync<WebAudit, QCoreQueueDto>(WebAudit.CreateInstance("Queue's remark has been modified.", AuditTypeEnum.Modify, _clock, ModuleEnum.ServicePoint, await GetContextUser()), oldDto, dto);

            return Ok(dto);
        }



        [HttpPost("CallNextQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CallNextQueue([FromBody] Guid guid)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.CallNextQueueAsync(guid, user);

            if (queue == null)
            {
                return BadRequest("There's no queue in the list to call!");
            }

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueStatusChanged(queue.QueueNumber);
            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpPost("CallQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CallQueue([FromBody] ServicePointCallQueueDto input)
        {
            var user = await GetContextUser();

            var queueList = await _servicePointMgr.GetQueueListAsync(input.ServicePointGuid);
            var currentQueue = queueList.FirstOrDefault(q => q.Guid == input.QueueGuid);

            if (currentQueue == null)
            {
                return BadRequest("Queue not found");
            }

            // Check if queue is already serving
            if (currentQueue.StatusId == (int)QueueStatusEnum.Serving)
            {
                var queue = await _servicePointMgr.CallQueueAsync(input.ServicePointGuid, input.QueueGuid, user);
                await _displayHub.Clients.All.QueueRecalled(currentQueue.QueueNumber);


                var dtoRecall = _mapper.Map<QCoreQueueDto>(currentQueue);
                return Ok(dtoRecall);
            }
            else
            {
                
                var queue = await _servicePointMgr.CallQueueAsync(input.ServicePointGuid, input.QueueGuid, user);

                await UpdateKioskSignalRHubs(queue.Service);
                await _displayHub.Clients.All.QueueStatusChanged(queue.QueueNumber);
                await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

                var dto = _mapper.Map<QCoreQueueDto>(queue);
                return Ok(dto);
            }
        }

        [HttpPost("EndQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> EndQueue([FromBody]Guid guid)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.EndQueueAsync(guid, user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueEnded(queue.QueueNumber);

            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("MissQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> MissQueue([FromBody]Guid guid)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.MissQueueAsync(guid, user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueMissed(queue.QueueNumber);
            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("StoreQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> StoreQueue([FromBody]Guid guid)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.StoreQueueAsync(guid, user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueStored(queue.QueueNumber);
            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());



            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("ReactivateQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> ReactivateQueue([FromBody]ServicePointReactivateQueueDto input)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.ReactivateQueueAsync(input.ServicePointGuid, input.QueueGuid, user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueReactivated(queue.QueueNumber);
            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("ReactivateAndCallQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> ReactivateAndCallQueue(
        [FromBody] ServicePointCallQueueDto input)
        {
            var user = await GetContextUser();

            Queue queue;


            queue = await _servicePointMgr.ReactivateAndCallQueueAsync(
                    input.ServicePointGuid,
                    input.QueueGuid,
                    user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueStatusChanged(queue.QueueNumber);
            await _eTicketHub.Clients.Group(queue.Service.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());


            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpPost("TransferQueue")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> TransferQueue([FromBody]ServicePointTransferQueueDto input)
        {
            var user = await GetContextUser();

            var queue = await _servicePointMgr.TransferQueueAsync(input.ServicePointGuid, input.ServiceGuid, user);

            await UpdateKioskSignalRHubs(queue.Service);
            await _displayHub.Clients.All.QueueTransferred(queue.QueueNumber);
             await _eTicketHub.Clients.Group(queue.Guid.ToString()).QueueStatusChanged(queue.Service.Guid.ToString());

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpGet("SearchQueues")]
        [RequireModulePermissionFilter(ModulePermission = ModuleEnum.ServicePoint)]
        [Authorize]
        public async Task<ActionResult<List<QCoreQueueDto>>> SearchQueues(string queueNumberFilter)
        {
            var queue = await _queueMgr.SearchActiveQueues(queueNumberFilter);

            var dto = _mapper.Map<List<QCoreQueueDto>>(queue);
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

        [NonAction]
        public void ValidatePaginationNumbers(int pageNum, int pageSize)
        {
            if (pageNum <= 0)
                throw new ArgumentException("Page number can't be less than 1!", nameof(pageNum));

            if (pageSize <= 0)
                throw new ArgumentException("Page size can't be less than or equal to 0!", nameof(pageSize));
        }

    }
}

