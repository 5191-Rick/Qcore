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
using QCore.QM.Helpers;
using Swashbuckle.AspNetCore.Annotations;
using System.Buffers.Text;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [Produces("application/json")]
    public class AppointmentController : ControllerBase
    {
        private readonly IJwtTokenMgr _jwtMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly INodaClock _clock;

        public AppointmentController( 
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreAuditMgr auditMgr,
                                        IQCoreServiceMgr serviceMgr,
                                        IMapper mapper,
                                        INodaClock clock)
        {
            _jwtMgr = jwtMgr;
            _mapper = mapper;
            _serviceMgr = serviceMgr;
            _clock = clock;
            _auditMgr = auditMgr;
        }

        [HttpGet("GetAppointmentJwt")]
        public async Task<ActionResult<string>> GetAppointmentDetails(Guid apptGuid)
        {
            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create(AppointmentActionFilter.AppointmentIdClaimName(), "1"));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            RegisterAppointmentConfirmAppointmentResponseDto response = new RegisterAppointmentConfirmAppointmentResponseDto
            {
                AppointmentJwt = jwtStr,
            };

            return jwtStr;
        }

        [HttpGet("GetAppointmentDetails")]
        [AppointmentActionFilter]
        [AppointmentActionEnableSwagger]
        public async Task<ActionResult<AppointmentDto>> GetAppointmentDetails()
        {
            return new AppointmentDto { Guid = Guid.NewGuid(), ClientContact = "TODO", CanCheckInNow = true, HasCheckedIn = false, Timeslot = DateTime.Now };
        }

        [HttpPost("CheckinAppointment")]
        [AppointmentActionFilter]
        [AppointmentActionEnableSwagger]
        public async Task<ActionResult<QCoreQueueDto>> CheckinAppointment()
        {
            return new QCoreQueueDto { Guid = Guid.NewGuid(), QueueNumber = "TODO", Remarks="TODO",CreateTime = DateTime.Now, StatusId = (int)QueueStatusEnum.Waiting, StatusName = "Waiting" };
        }

        [NonAction]
        public async Task<Guid?> GetPreappointmentGuidAsync()
        {
            Guid? guid = HttpContext.Items["preappointmentGuid"] as Guid?;

            if(guid is null)
            {
                throw new InvalidOperationException("Missing/Invalid Preappointment from header");
            }

            return guid;
        }

    }
}

