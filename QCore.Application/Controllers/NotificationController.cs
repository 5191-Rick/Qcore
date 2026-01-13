using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using NuGet.Protocol;
using QCore.Infrastructure.Filters;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.Dto;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.Helpers;
using Swashbuckle.AspNetCore.Annotations;
using System.Buffers.Text;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class NotificationController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly IEmailMgr _emailMgr;
        private readonly ISmsMgr _smsMgr;

        public NotificationController( 
                                        IQCoreAuditMgr auditMgr,
                                        IMapper mapper,
                                        INodaClock clock,
                                        ISmsMgr smsMgr,
                                        IEmailMgr emailMgr)
        {
            _mapper = mapper;
            _clock = clock;
            _auditMgr = auditMgr;
            _emailMgr = emailMgr;
            _smsMgr = smsMgr;
        }

        #if DEBUG
        [HttpPost("DevTestSms")]
        public async Task<ActionResult> DevTestSms(SendSmsDto input)
        {
            await _smsMgr.SendSmsAsync(input);

            return Ok();
        }

        [HttpPost("DevTestEmail")]
        public async Task<ActionResult> DevTestEmail(SendEmailDto input)
        {
            await _emailMgr.SendEmailAsync(input);

            return Ok();
        }
        #endif

    }
}

