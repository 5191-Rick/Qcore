using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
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
using Swashbuckle.AspNetCore.Annotations;
using System.Buffers.Text;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [Produces("application/json")]
    public class AndroidKioskController : ControllerBase
    {
        private readonly IQCoreKioskMgr _kioskMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IJwtTokenMgr _jwtMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public AndroidKioskController( 
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreKioskMgr kioskMgr, 
                                        IQCoreServiceMgr serviceMgr, 
                                        IQCoreAuditMgr auditMgr,
                                        IMapper mapper,
                                        IConfiguration configuration,
                                        IHubContext<KioskHub,IKioskHub> kioskHub,
                                        INodaClock clock)
        {
            _jwtMgr = jwtMgr;
            _kioskMgr = kioskMgr;
            _serviceMgr = serviceMgr;
            _mapper = mapper;
            _configuration = configuration;
            _kioskHub = kioskHub;
            _clock = clock;
            _auditMgr = auditMgr;
        }

        [HttpGet("GetServiceList/")]
        [AllowAnonymous]
        [AndroidKioskActionFilter]
        public async Task<List<QCoreServiceCompactForKioskDto>> GetQueueList([FromHeader(Name = AndroidKioskActionFilter.HeaderName)] string header)
        {
            var kiosk = await GetKioskViaHeaderAsync();

            List<Service> serviceList = await _kioskMgr.GetServiceListAsync(kiosk.Guid);
            var dto = _mapper.Map<List<QCoreServiceCompactForKioskDto>>(serviceList);

            await _auditMgr.RecordActivityAuditAndSaveAsync<KioskAudit>(KioskAudit.CreateInstance("Kiosk retrieved service list", AuditTypeEnum.Access, _clock, kiosk, KioskTypeEnum.EKiosk));

            return dto;
        }

        [HttpPost("CreateQueue")]
        [AndroidKioskActionFilter]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromHeader(Name = AndroidKioskActionFilter.HeaderName)]string header, [FromBody]AndroidKioskCreateQueueDto input)
        {
            var kiosk = await GetKioskViaHeaderAsync();
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, AndroidKioskCreateQueueDto>(KioskAudit.CreateInstance($"Attempting to create new queue at Android Kiosk...", AuditTypeEnum.CreationData, _clock, kiosk, KioskTypeEnum.AndroidMachineKiosk), input);

            var queue = await _kioskMgr.CreateQueueAsync(kiosk.Guid, input.ServiceGuid, string.Empty);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordCreatedActivityAuditAsync<KioskAudit, QCoreQueueDto>(KioskAudit.CreateInstance($"Kiosk created queue.", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), dto);

            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create("TicketGuid", queue.Guid.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<KioskAudit, String>(KioskAudit.CreateInstance($"JWT Token Created for ETicket of Guid {queue.Guid}", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), jwtStr);

            return Ok(dto);
        }

        [HttpGet("GetSecretKey")]
        [AllowAnonymous]
        [AndroidKioskCodeFilter]
        public async Task<ActionResult<QCoreKioskSecretKeyResponseDto>> GetSecretKey([FromHeader(Name = AndroidKioskCodeFilter.HeaderName)] string header)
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

        [HttpPost("GenerateJwtToken")]
        [AllowAnonymous]
        public async Task<ActionResult<String>> GenerateJwtToken(QCoreAndroidGenerateJwtDto dto)
        {
            var apiKey = Request.Headers["Authorization"].FirstOrDefault();
            var expectedApiKey = _configuration["Api_Key"];

            if (string.IsNullOrEmpty(apiKey) || apiKey != expectedApiKey)
            {
                return Unauthorized("Invalid or missing API key");
            }

            var kiosk = await _kioskMgr.GetAsync(dto.KioskGuid);

            if (kiosk == null)
            {
                return BadRequest("Invalid Kiosk GUID");
            }

            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, QCoreAndroidGenerateJwtDto>(KioskAudit.CreateInstance($"Attempting to create jwt token for Android Kiosk...", AuditTypeEnum.CreationData, _clock, kiosk, KioskTypeEnum.EKiosk), dto);

            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create("KioskId", kiosk.Id.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromMinutes(30));

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<KioskAudit, String>(KioskAudit.CreateInstance($"JWT Token Created for Android Kiosk of Guid {kiosk.Guid}", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), jwtStr);

            return jwtStr;
        }

        [NonAction]
        public async Task<Kiosk> GetKioskViaHeaderAsync()
        {
            var kiosk = HttpContext.Items["AndroidKiosk"] as Kiosk;

            if (kiosk == null)
            {
                throw new ArgumentException("Invalid Android Kiosk");
            }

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
                                                                 await _serviceMgr.GetWaitingQueuesCountAsync(service));
        }
    }
}

