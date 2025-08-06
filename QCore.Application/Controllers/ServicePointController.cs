using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.Helper;

namespace TestingGround.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePointController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IMapper _mapper;

        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public ServicePointController(QCoreContext context, 
                                        IQCoreServicePointMgr servicePointMgr, 
                                        IMapper mapper, 
                                        IHubContext<DisplayHub, IDisplayHub> displayHub, 
                                        IHubContext<KioskHub, IKioskHub> kioskHub )
        {
            _context = context;
            _servicePointMgr = servicePointMgr;
            _mapper = mapper;
            _displayHub = displayHub;
            _kioskHub = kioskHub;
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
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetQueueList(Guid guid)
        {
            List<Queue> queueList = await _servicePointMgr.GetQueueListAsync(guid);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return dto;
        }

        [HttpGet("GetStoredQueueList/{guid}")]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetStoredQueueList(Guid guid)
        {
            List<Queue> queueList = await _servicePointMgr.GetStoredQueueListAsync(guid);
            var dto = _mapper.Map<List<QCoreQueueDto>>(queueList);

            return dto;
        }

        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreServicePointDto>> GetList()
        {
            List<ServicePoint> servicePoint = await _servicePointMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServicePointDto>>(servicePoint);

            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<QCoreServicePointDto> Create(QCoreServicePointCreateDto data)
        {
            ServicePoint servicePoint = await _servicePointMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreServicePointDto>(servicePoint);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<QCoreServicePointDto> Edit([FromBody] QCoreServicePointEditDto data)
        {
            ServicePoint servicePoint = await _servicePointMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreServicePointDto>(servicePoint);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            return await _servicePointMgr.DeleteAsync(guid);
        }


        [HttpPost("CreateQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]ServicePointCreateQueueDto input)
        {
            var queue = await _servicePointMgr.CreateQueueAsync(input.ServicePointGuid, input.ServiceGuid);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpPost("CallNextQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CallNextQueue([FromBody] Guid guid)
        {
            var queue = await _servicePointMgr.CallNextQueueAsync(guid);

            if (queue == null)
            {
                return BadRequest("There's no queue in the list to call!");
            }

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpPost("CallQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CallQueue([FromBody]ServicePointCallQueueDto input)
        {
            var queue = await _servicePointMgr.CallQueueAsync(input.ServicePointGuid, input.QueueGuid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("EndQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> EndQueue([FromBody]Guid guid)
        {
            var queue = await _servicePointMgr.EndQueueAsync(guid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("MissQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> MissQueue([FromBody]Guid guid)
        {
            var queue = await _servicePointMgr.MissQueueAsync(guid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("StoreQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> StoreQueue([FromBody]Guid guid)
        {
            var queue = await _servicePointMgr.StoreQueueAsync(guid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("ReactivateQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> ReactivateQueue([FromBody]ServicePointReactivateQueueDto input)
        {
            var queue = await _servicePointMgr.ReactivateQueueAsync(input.ServicePointGuid, input.QueueGuid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [HttpPost("TransferQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> TransferQueue([FromBody]ServicePointTransferQueueDto input)
        {
            var queue = await _servicePointMgr.TransferQueueAsync(input.ServicePointGuid, input.ServiceGuid);

            await UpdateSignalRHubs(queue, queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);
            return Ok(dto);
        }

        [NonAction]
        public int GetNumberOfWaitingQueuesInService(Service service)
        {
            int waitingQueuesCount = service.Queues.Count(q => q.StatusId == (int)QueueStatusEnum.Waiting);

            return waitingQueuesCount;
        }

        [NonAction]
        public async Task UpdateSignalRHubs(Queue? queue, Service? service)
        {
            await UpdateDisplaySignalRHubs(queue);
            await UpdateKioskSignalRHubs(service);
        }

        [NonAction]
        public async Task UpdateDisplaySignalRHubs(Queue? queue)
        {
            if (queue != null)
               

            switch ((QueueStatusEnum)queue.StatusId)
            {
                case QueueStatusEnum.Waiting:
                case QueueStatusEnum.Serving:
                    await _displayHub.Clients.All.QueueStatusChanged(queue.QueueNumber);
                    break;

                case QueueStatusEnum.Ended:
                    await _displayHub.Clients.All.QueueEnded(queue.QueueNumber);
                    break;

                case QueueStatusEnum.Missed:
                    await _displayHub.Clients.All.QueueMissed(queue.QueueNumber);
                    break;

                case QueueStatusEnum.Stored:
                    await _displayHub.Clients.All.QueueStored(queue.QueueNumber);
                    break;

                case QueueStatusEnum.Transferred:
                    await _displayHub.Clients.All.QueueTransferred(queue.QueueNumber);
                    break;

                case QueueStatusEnum.Reactivated:
                    await _displayHub.Clients.All.QueueReactivated(queue.QueueNumber);
                    break;

                default:
                    break;
            }

        }
        [NonAction]
        public async Task UpdateKioskSignalRHubs(Service? service)
        {
            if (service != null)
                await _kioskHub.Clients.All.ServiceWaitingNumChanged(service.Guid.ToString(), 
                                                                     GetNumberOfWaitingQueuesInService(service));
        }
    }
}

