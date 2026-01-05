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
using System.Buffers.Text;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [Produces("application/json")]
    public class ETicketController : ControllerBase
    {
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IMapper _mapper;
        private readonly IJwtTokenMgr _jwtMgr;
        private readonly INodaClock _clock;
        private readonly IQCoreAuditMgr _auditMgr;

        private readonly IHubContext<ETicketHub, IETicketHub> _eTicketHub;

        public ETicketController( 
                                        IQCoreQueueMgr queueMgr, 
                                        IMapper mapper,
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreAuditMgr auditMgr,
                                        INodaClock clock,
                                        IHubContext<ETicketHub, IETicketHub> eTicketHub )
        {
            _queueMgr = queueMgr;
            _mapper = mapper;
            _jwtMgr = jwtMgr;
            _auditMgr = auditMgr;
            _clock = clock;
            _eTicketHub = eTicketHub;
        }

        [HttpGet("GetQueueDetail")]
        [ETicketActionFilter]
        [ETicketActionEnableSwagger]
        public async Task<QCoreQueueDto> GetQueueDetail()
        {
            var queue = await GetQueueAsync();

            if(queue.IsArchived)
            {
                throw new ArgumentException("Queue has already expired");
            }

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            dto.CurrentPosition = await _queueMgr.GetQueuePositionAsync(queue);
            return dto;
        }

        [HttpGet("HasActiveETicket/")]
        [ETicketHasActiveActionFilter]
        [ETicketHasActiveActionEnableSwagger]
        [AllowAnonymous]
        public async Task<bool> HasActiveETicket()
        {
            bool? hasActiveTicket = HttpContext.Items["HasActiveTicket"] as bool?;

            if(!hasActiveTicket.HasValue || !hasActiveTicket.Value)
            {
                return false;
            }

            return true;
        }

        [HttpGet("GetETicketJwt")]
        [AllowAnonymous]
        public async Task<ActionResult<QCoreQueueDto>> GetETicketJwt(Guid queueGuid)
        {
            await _auditMgr.RecordActivityAuditAsync<WebAudit>(WebAudit.CreateInstance($"Attempting to create JWT Token for exisitng queue...", AuditTypeEnum.Access, _clock, ModuleEnum.Greeter, null));

            var queue = await _queueMgr.GetAsync(queueGuid);

            if (queue == null)
            {
                return BadRequest("Queue does not exist.");
            }

            if(queue.IsArchived)
            {
                return BadRequest("Queue has already expired");
            }

            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create("TicketGuid", queue.Guid.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            await _auditMgr.RecordActivityAuditAsync<WebAudit>(WebAudit.CreateInstance($"JWT Token Created for ETicket of Guid {queue.Guid}", AuditTypeEnum.Access, _clock, ModuleEnum.Greeter, null));

            return Ok(jwtStr);
        }


        [NonAction]
        public async Task<Queue> GetQueueAsync()
        {
            Queue queue = HttpContext.Items["eTicket"] as Queue;

            if(queue is null)
            {
                throw new InvalidOperationException("Missing/Invalid ETicket from header");
            }

            return queue;
        }
    }
}

