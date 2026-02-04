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
    public class EKioskController : ControllerBase
    {
        private readonly IQCoreKioskMgr _kioskMgr;
        private readonly IJwtTokenMgr _jwtMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IHubContext<KioskHub, IKioskHub> _kioskHub;

        public EKioskController( 
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreKioskMgr kioskMgr, 
                                        IQCoreServiceMgr serviceMgr, 
                                        IQCoreAuditMgr auditMgr,
                                        IMapper mapper,
                                        IHubContext<KioskHub,IKioskHub> kioskHub,
                                        INodaClock clock)
        {
            _jwtMgr = jwtMgr;
            _kioskMgr = kioskMgr;
            _serviceMgr = serviceMgr;
            _mapper = mapper;
            _kioskHub = kioskHub;
            _clock = clock;
            _auditMgr = auditMgr;
        }

        [HttpGet("Get")]
        [AllowAnonymous]
        [EKioskActionFilter]
        public async Task<QCoreEKioskDto> Get([FromHeader(Name = EKioskActionFilter.HeaderName)]string header)
        {
            var kiosk = await GetEKioskViaHeaderAsync();

            var dto = _mapper.Map<QCoreEKioskDto>(kiosk);

            return dto;
        }

        [HttpGet("GetServiceList/")]
        [AllowAnonymous]
        [EKioskActionFilter]
        public async Task<List<QCoreServiceCompactForKioskDto>> GetQueueList([FromHeader(Name = EKioskActionFilter.HeaderName)]string header)
        {
            var kiosk = await GetEKioskViaHeaderAsync();

            List<Service> serviceList = await _kioskMgr.GetServiceListAsync(kiosk.Guid);
            var dto = _mapper.Map<List<QCoreServiceCompactForKioskDto>>(serviceList);

            await _auditMgr.RecordActivityAuditAndSaveAsync<KioskAudit>(KioskAudit.CreateInstance("EKiosk retrieved service list", AuditTypeEnum.Access, _clock, kiosk, KioskTypeEnum.EKiosk));

            return dto;
        }

        [HttpPost("CreateQueue")]
        [AllowAnonymous]
        [EKioskActionFilter]
        public async Task<ActionResult<QCoreQueueDto>> CreateQueue([FromHeader(Name = EKioskActionFilter.HeaderName)]string header,[FromBody]EKioskCreateQueueDto input)
        {
            var kiosk = await GetEKioskViaHeaderAsync();
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, EKioskCreateQueueDto>(KioskAudit.CreateInstance($"Attempting to create new queue at EKiosk...", AuditTypeEnum.CreationData, _clock, kiosk, KioskTypeEnum.EKiosk), input);

            var totpHelper = new TOTPHelper();

            var queue = await _kioskMgr.CreateQueueAsync(kiosk.Guid, input.ServiceGuid, string.Empty);

            if (queue == null)
            {
                return BadRequest("Unable to create new queue");
            }

            await UpdateKioskSignalRHubs(queue.Service);

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            await _auditMgr.RecordCreatedActivityAuditAsync<KioskAudit, QCoreQueueDto>(KioskAudit.CreateInstance($"EKiosk created queue.", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), dto);

            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create("TicketGuid", queue.Guid.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<KioskAudit, String>(KioskAudit.CreateInstance($"JWT Token Created for ETicket of Guid {queue.Guid}", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), jwtStr);

            return Ok(jwtStr);
        }

        [HttpGet("GetQueuePosition/{queueNumber}")]
        [AllowAnonymous]
        [EKioskActionFilter]
        public async Task<ActionResult<QCoreQueuePositionDto>> GetQueuePosition([FromHeader(Name = EKioskActionFilter.HeaderName)]string header, string queueNumber)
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

        [HttpGet("GetSecretKey")]
        [AllowAnonymous]
        [EKioskCodeFilter]
        public async Task<ActionResult<QCoreKioskSecretKeyResponseDto>> GetSecretKey([FromHeader(Name = EKioskCodeFilter.HeaderName)]string header)
        {
            try
            {
                var kiosk = await GetEKioskViaHeaderAsync();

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
        public async Task<ActionResult<String>> GenerateJwtToken(QCoreEKioskGenerateJwtDto dto)
        {
            var kiosk = await _kioskMgr.GetAsync(dto.KioskGuid);

            if (kiosk == null)
            {
                return BadRequest("Invalid Kiosk GUID");
            }

            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<KioskAudit, QCoreEKioskGenerateJwtDto>(KioskAudit.CreateInstance($"Attempting to create jwt token for EKiosk...", AuditTypeEnum.CreationData, _clock, kiosk, KioskTypeEnum.EKiosk), dto);

            TOTPHelper totp = new TOTPHelper();

            if(!totp.ValidateTOTP(kiosk.SecretKey, dto.Totp.ToString()))
            {
                return BadRequest("Invalid Totp value"); 
            }

            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create("KioskId", kiosk.Id.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromMinutes(30));

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<KioskAudit, String>(KioskAudit.CreateInstance($"JWT Token Created for EKiosk of Guid {kiosk.Guid}", AuditTypeEnum.Create, _clock, kiosk, KioskTypeEnum.EKiosk), jwtStr);

            return jwtStr;
        }

        #if DEBUG
        [HttpPost("DevGenerateTotp")]
        [AllowAnonymous]
        [EKioskCodeFilter]
        public async Task<ActionResult<String>> DevGenerateTotp([FromHeader(Name = EKioskCodeFilter.HeaderName)]string header)
        {
            //This function should only be for dev purposes
            var kiosk = await GetEKioskViaHeaderAsync();

            TOTPHelper totp = new TOTPHelper();

            return totp.GenerateTOTP(kiosk.SecretKey);
        }
        #endif


        [NonAction]
        public async Task<Kiosk> GetEKioskViaHeaderAsync()
        {
            var kiosk = HttpContext.Items["eKiosk"] as Kiosk;

            if (kiosk == null)
            {
                throw new ArgumentException("Invalid EKiosk");
            }

            return kiosk;
        }


        [NonAction]
        public async Task UpdateKioskSignalRHubs(Service service)
        {
            await _kioskHub.Clients.All.ServiceWaitingNumChanged(service.Guid.ToString(), 
                                                                 await _serviceMgr.GetWaitingQueuesCountAsync(service));
        }
    }
}

