using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using QCore.Infrastructure.Filters;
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
    public class ETicketController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IMapper _mapper;

        private readonly IHubContext<ETicketHub, IETicketHub> _eTicketHub;

        public ETicketController(QCoreContext context, 
                                        IQCoreQueueMgr queueMgr, 
                                        IMapper mapper,
                                        IHubContext<ETicketHub, IETicketHub> eTicketHub )
        {
            _context = context;
            _queueMgr = queueMgr;
            _mapper = mapper;
            _eTicketHub = eTicketHub;
        }

        [HttpGet("GetQueueDetail")]
        [ETicketActionFilter]
        [ETicketActionEnableSwagger]
        public async Task<QCoreQueueDto> GetQueueDetail()
        {
            var queue = await GetQueueAsync();

            var dto = _mapper.Map<QCoreQueueDto>(queue);

            dto.CurrentPosition = await _queueMgr.GetQueuePositionAsync(queue);
            return dto;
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

