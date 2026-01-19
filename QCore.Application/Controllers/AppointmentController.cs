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
using System.Reflection.Metadata.Ecma335;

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
        private readonly IOtpMgr _otpMgr;
        private readonly INodaClock _clock;

        public AppointmentController( 
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreAuditMgr auditMgr,
                                        IQCoreServiceMgr serviceMgr,
                                        IOtpMgr otpMgr,
                                        IMapper mapper,
                                        INodaClock clock)
        {
            _jwtMgr = jwtMgr;
            _mapper = mapper;
            _serviceMgr = serviceMgr;
            _otpMgr = otpMgr;   
            _clock = clock;
            _auditMgr = auditMgr;
        }

        [HttpPost("RequestOtp")]
        [EnableRateLimiting("AppointmentOtpRequestLimiter")]
        public async Task<ActionResult<OtpDto>> RequestOtp(ManageAppointmentRequestOtpDto input)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Creating OTP for Managing Appointment...", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            var otp = await _otpMgr.CreateOtpAsync(input.Contact, OtpPurposeEnum.Appointment);

            var dto = _mapper.Map<OtpDto>(otp);

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Created for Managing Appointment of Guid {otp.Guid}", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            return Ok(dto);
        }


        [HttpPost("VerifyOtp")]
        public async Task<ActionResult<string>> VerifyOtp(ManageAppointmentVerifyOtpDto input)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Verifying OTP for Managing Appointment with OTP GUID of {input.Otp}...", AuditTypeEnum.Verify, _clock, ModuleEnum.Appointment, null));
            var success = await _otpMgr.VerifyOtpAsync(input.OtpGuid, input.Otp);

            if (!success)
            {
                var failedOtp = await _otpMgr.GetOtpAsync(input.OtpGuid);
                var failedDto = _mapper.Map<OtpDto>(failedOtp);
                return BadRequest(failedDto);
            }

            var otp = await _otpMgr.GetOtpAsync(input.OtpGuid);
            var preApptGuid = Guid.NewGuid().ToString();
            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create(ManageAppointmentActionFilter.ManageAppointmentContactClaimName(), otp.Contact));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Verified for OTP GUID of {input.Otp}. JWT for Managing Appointment has been generated.", AuditTypeEnum.Verify, _clock, ModuleEnum.Appointment, null));

            return jwtStr;
        }

        [HttpPost("ResendOtp")]
        public async Task<ActionResult<OtpDto>> ResendOtp(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Resending OTP for Managing Appointment with OTP GUID of {guid}...", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            var otp = await _otpMgr.ResendOtpAsync(guid, OtpPurposeEnum.Appointment);

            var dto = _mapper.Map<OtpDto>(otp);

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Resent for OTP of Guid {otp.Guid}", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            return dto;
        }


        [HttpGet("GetActiveAppointments")]
        [ManageAppointmentActionFilter]
        [ManageAppointmentActionEnableSwagger]
        public async Task<List<AppointmentDto>> GetActiveAppointments()
        {
            List<AppointmentDto> dtoList = new List<AppointmentDto>();

            return dtoList;
        }


        [HttpGet("GetAppointmentServiceList")]
        [ManageAppointmentActionFilter]
        [ManageAppointmentActionEnableSwagger]
        public async Task<List<QCoreServiceDto>> GetAppointmentServiceList()
        {
            var list = await _serviceMgr.GetAppointmentServiceListAsync();

            var dtoList = _mapper.Map<List<QCoreServiceDto>>(list);

            return dtoList;
        }

        [HttpGet("GetOpenAppointmentList")]
        [ManageAppointmentActionFilter]
        [ManageAppointmentActionEnableSwagger]
        public async Task<RegisterAppointmentOpenTimeslotsDto> GetOpenAppointmentList()
        {
            RegisterAppointmentOpenTimeslotsDto dto = new RegisterAppointmentOpenTimeslotsDto()
            {
                StartDateRange = DateTime.Now.Date.AddDays(1),
                EndDateRange = DateTime.Now.Date.AddDays(14),
                OpenTimeSlotDates = new List<RegisterAppointmentTimeslotDateDto>(),
            };

            Random r = new Random();
            for (var date = dto.StartDateRange; date <= dto.EndDateRange; date = date.AddDays(1))
            {

                if (r.Next(0, 10) >= 5)
                {
                    var day = date.Date;
                    day = day.AddHours(8);
                    day = day.AddMinutes(30);

                    var timeslotDateDto = new RegisterAppointmentTimeslotDateDto()
                    {
                        Date = day.Date,
                        OpenTimeSlots = new List<RegisterAppointmentTimeslotDto>()
                    };

                    for (var startTime = day; startTime <= day.AddHours(10); startTime = startTime.AddHours(1))
                    {
                        var timeslotDto = new RegisterAppointmentTimeslotDto();
                        timeslotDto.Timestamp = startTime;
                        timeslotDto.AvailableSlots = r.Next(0, 3);

                        if (timeslotDto.AvailableSlots > 0)
                            timeslotDateDto.OpenTimeSlots.Add(timeslotDto);
                    }

                    if(timeslotDateDto.OpenTimeSlots.Count > 0)
                        dto.OpenTimeSlotDates.Add(timeslotDateDto);
                        
                }
            }

            return dto;
        }

        [HttpPost("ConfirmAppointment")]
        [ManageAppointmentActionFilter]
        [ManageAppointmentActionEnableSwagger]
        public async Task<ActionResult<AppointmentDto>> ConfirmAppointment(RegisterAppointmentConfirmAppointmentDto input)
        {
            return new AppointmentDto { Guid = Guid.NewGuid(), 
                                            ClientContact = "TODO",
                                            ServiceName = "TODO",
                                            Timeslot = input.Timeslot,
                                            CanCheckInNow = false,
                                            HasCheckedIn = false,
                                            CheckedInTime = null,
                                            CreatedTimestamp = DateTime.Now };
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
        public async Task<string?> GetManageAppointmentClientContactAsync()
        {
            string? clientContact = HttpContext.Items[ManageAppointmentActionFilter.ManageAppointmentContactClaimName()] as string;

            if(clientContact is null)
            {
                throw new InvalidOperationException("Missing/Invalid Manage Appointment Client Contact header");
            }

            return clientContact;
        }

        [NonAction]
        public async Task<Guid?> GetAppointmentGuidAsync()
        {
            Guid? guid = HttpContext.Items[AppointmentActionFilter.AppointmentResultName()] as Guid?;

            if(guid is null)
            {
                throw new InvalidOperationException("Missing/Invalid Appointment GUID header");
            }

            return guid;
        }

    }
}

