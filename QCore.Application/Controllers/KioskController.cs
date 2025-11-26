using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Dto;
using QCore.QM.DTO.DataModel;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KioskController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreKioskMgr _kioskMgr;
        private readonly IMapper _mapper;

        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public KioskController(QCoreContext context, 
                                        IQCoreKioskMgr kioskMgr, 
                                        IMapper mapper,
                                        IHubContext<KioskHub, IKioskHub> kioskHub )
        {
            _context = context;
            _kioskMgr = kioskMgr;
            _mapper = mapper;
            _kioskHub = kioskHub;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreKioskDto> Get(Guid guid)
        {
            Kiosk kiosk = await _kioskMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            return dto;
        }

        [HttpGet("GetServiceList/{guid}")]
        [Authorize]
        public async Task<List<QCoreServiceCompactForKioskDto>> GetQueueList(Guid guid)
        {
            List<Service> serviceList = await _kioskMgr.GetServiceListAsync(guid, KioskTypeEnum.PhysicalKiosk);
            var dto = _mapper.Map<List<QCoreServiceCompactForKioskDto>>(serviceList);

            return dto;
        }

        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreKioskDto>> GetList()
        {
            List<Kiosk> servicePoint = await _kioskMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreKioskDto>>(servicePoint);

            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<QCoreKioskDto> Create(QCoreKioskCreateDto data)
        {
            Kiosk kiosk = await _kioskMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<QCoreKioskDto> Edit([FromBody] QCoreKioskEditDto data)
        {
            Kiosk kiosk = await _kioskMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreKioskDto>(kiosk);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            return await _kioskMgr.DeleteAsync(guid);
        }


        [HttpPost("CreateQueue")]
        [Authorize]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]KioskCreateQueueDto input)
        {
            var queue = await _kioskMgr.CreateQueueAsync(input.KioskGuid, input.ServiceGuid, KioskTypeEnum.PhysicalKiosk);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpGet("GetQueuePosition/{queueNumber}")]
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

        [NonAction]
        public int GetNumberOfWaitingQueuesInService(Service service)
        {
            int waitingQueuesCount = service.Queues.Count(q => q.StatusId == (int)QueueStatusEnum.Waiting);

            return waitingQueuesCount;
        }

        [NonAction]
        public async Task UpdateKioskSignalRHubs(Service service)
        {
            await _kioskHub.Clients.All.ServiceWaitingNumChanged(service.Guid.ToString(), 
                                                                 GetNumberOfWaitingQueuesInService(service));
        }
    }
}

