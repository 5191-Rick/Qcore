using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Dto;
using QCore.QM.DTO.DataModel;
using QCore.QM.Helpers;
using System.Buffers.Text;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class EKioskController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreKioskMgr _kioskMgr;
        private readonly IMapper _mapper;
        private readonly INodaClock _clock;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public EKioskController(QCoreContext context, 
                                        IQCoreKioskMgr kioskMgr, 
                                        IMapper mapper,
                                        IHubContext<KioskHub,IKioskHub> kioskHub,
                                        INodaClock clock)
        {
            _context = context;
            _kioskMgr = kioskMgr;
            _mapper = mapper;
            _kioskHub = kioskHub;
            _clock = clock;
        }

        [HttpGet("Get")]
        [EKioskActionFilter]
        public async Task<QCoreEKioskDto> Get()
        {
            var kiosk = await GetEKioskViaCodeAsync();

            var dto = _mapper.Map<QCoreEKioskDto>(kiosk);

            return dto;
        }

        [HttpGet("GetServiceList/")]
        [EKioskActionFilter]
        public async Task<List<QCoreServiceCompactForKioskDto>> GetQueueList()
        {
            var kiosk = await GetEKioskViaCodeAsync();

            List<Service> serviceList = await _kioskMgr.GetServiceListAsync(kiosk.Guid);
            var dto = _mapper.Map<List<QCoreServiceCompactForKioskDto>>(serviceList);

            return dto;
        }

        [HttpPost("CreateQueue")]
        [EKioskActionFilter]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromBody]EKioskCreateQueueDto input)
        {
            var kiosk = await GetEKioskViaCodeAsync();
            var totpHelper = new TOTPHelper(_clock);

            if (!totpHelper.ValidateTOTP(kiosk.SecretKey, input.Totp))
            {
                return Unauthorized(new { message = "Invalid or expired TOTP" });
            }


           
            var queue = await _kioskMgr.CreateQueueAsync(kiosk.Guid, input.ServiceGuid);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            return Ok(dto);
        }

        [HttpGet("GetQueuePosition/{queueNumber}")]
        [EKioskActionFilter]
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

        [HttpGet("GetSecretKey/{code}")]
   
        public async Task<ActionResult<QCoreKioskSecretKeyResponseDto>> GetSecretKey(string code)
        {
            try
            {
                var secretKey = await _kioskMgr.GetSecretKeyByCodeAsync(code);

                return Ok(new QCoreKioskSecretKeyResponseDto
                {
                    SecretKey = secretKey
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the secret key" });
            }
        }

        [NonAction]
        public async Task<Kiosk> GetEKioskViaCodeAsync()
        {
            var code = HttpContext.Items["eKioskCode"]?.ToString() ?? "";
            Kiosk kiosk = await _kioskMgr.GetEKioskViaCode(code);

            return kiosk;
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

