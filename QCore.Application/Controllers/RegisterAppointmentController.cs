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
    public class RegisterAppointmentController : ControllerBase
    {
        private readonly IJwtTokenMgr _jwtMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IOtpMgr _otpMgr;
        private readonly INodaClock _clock;

        public RegisterAppointmentController( 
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
        public async Task<ActionResult<OtpDto>> RequestOtp(RegisterAppointmentRequestOtpDto input)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Creating OTP for Appointment...", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            var otp = await _otpMgr.CreateOtpAsync(input.Contact, OtpPurposeEnum.Appointment);

            var dto = _mapper.Map<OtpDto>(otp);

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Created for Appointment of Guid {otp.Guid}", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            return Ok(dto);
        }


        [HttpPost("VerifyOtp")]
        public async Task<ActionResult<RegisterAppointmentRequestOtpResponseDto>> VerifyOtp(RegisterAppointmentVerifyOtpDto input)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Verifying OTP for Appointment with OTP GUID of {input.Otp}...", AuditTypeEnum.Verify, _clock, ModuleEnum.Appointment, null));
            var success = await _otpMgr.VerifyOtpAsync(input.OtpGuid, input.Otp);

            if (!success)
            {
                var otp = await _otpMgr.GetOtpAsync(input.OtpGuid);
                var dto = _mapper.Map<OtpDto>(otp);
                return BadRequest(dto);
            }

            RegisterAppointmentRequestOtpResponseDto response = new RegisterAppointmentRequestOtpResponseDto();

            //Search for existing appointments/register appointments

            var preApptGuid = Guid.NewGuid().ToString();
            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create(RegisterAppointmentActionFilter.RegisterAppointmentGuidClaimName(), preApptGuid));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            response.RegisterAppointmentJwt = jwtStr;

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Verified for OTP GUID of {input.Otp}. JWT for Appointment has been generated.", AuditTypeEnum.Verify, _clock, ModuleEnum.Appointment, null));

            return response;
        }

        [HttpPost("ResendOtp")]
        public async Task<ActionResult<OtpDto>> ResendOtp(Guid guid)
        {
            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"Resending OTP for Appointment with OTP GUID of {guid}...", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            var otp = await _otpMgr.ResendOtpAsync(guid, OtpPurposeEnum.Appointment);

            var dto = _mapper.Map<OtpDto>(otp);

            await _auditMgr.RecordActivityAuditAndSaveAsync<WebAudit>(WebAudit.CreateInstance($"OTP Resent for OTP of Guid {otp.Guid}", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null));

            return dto;
        }

        [HttpGet("GetAppointmentServiceList")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
        public async Task<List<QCoreServiceDto>> GetAppointmentServiceList()
        {
            var list = await _serviceMgr.GetAppointmentServiceListAsync();

            var dtoList = _mapper.Map<List<QCoreServiceDto>>(list);

            return dtoList;
        }

        [HttpPost("SelectService")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
        public async Task<ActionResult<RegisterAppointmentDto>> SelectService(RegisterAppointmentSelectServiceDto input)
        {
            //TODO
            /*
            if (input.ServiceGuid == )
                return BadRequest("Invalid selection");
            */

            return new RegisterAppointmentDto { RegisterAppointmentStatus = "ServiceSelected", 
                                            RegisterAppointmentStatusId = (int)RegisterAppointmentStatusTypeEnum.ServiceSelected, 
                                            Guid = (await GetPreappointmentGuidAsync()).Value, 
                                            SelectedServiceName = "TODO",
                                            RegisteredTimestamp = DateTime.Now };
        }

        [HttpGet("GetOpenAppointmentList")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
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

        [HttpPost("SelectTimeslot")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
        public async Task<ActionResult<RegisterAppointmentDto>> SelectTimeslot([FromBody]RegisterAppointmentSelectTimeslotDto input)
        {
            return new RegisterAppointmentDto { RegisterAppointmentStatus = "Timeslot Selected", 
                                            RegisterAppointmentStatusId = (int)RegisterAppointmentStatusTypeEnum.TimeslotSelected, 
                                            SelectedServiceName = "TODO",
                                            SelectedTimeslot = DateTime.Now,
                                            Guid = (await GetPreappointmentGuidAsync()).Value, 
                                            RegisteredTimestamp = DateTime.Now };
        }

        [HttpGet("GetConfirmAppointmentDetails")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
        public async Task<ActionResult<RegisterAppointmentDto>> GetConfirmAppointmentDetails()
        {
            return new RegisterAppointmentDto { RegisterAppointmentStatus = "Timeslot Selected", 
                                            RegisterAppointmentStatusId = (int)RegisterAppointmentStatusTypeEnum.TimeslotSelected, 
                                            Guid = (await GetPreappointmentGuidAsync()).Value, 
                                            SelectedTimeslot = DateTime.Now,
                                            ClientContact = "TODO",
                                            RegisteredTimestamp = DateTime.Now };
        }

        [HttpPost("ConfirmAppointment")]
        [RegisterAppointmentActionFilter]
        [RegisterAppointmentActionEnableSwagger]
        public async Task<ActionResult<RegisterAppointmentDto>> ConfirmAppointment()
        {
            return new RegisterAppointmentDto { RegisterAppointmentStatus = "Appointment Confirmed", 
                                            RegisterAppointmentStatusId = (int)RegisterAppointmentStatusTypeEnum.AppointmentConfirmed, 
                                            Guid = (await GetPreappointmentGuidAsync()).Value, 
                                            SelectedTimeslot = DateTime.Now,
                                            CompletedTimestamp = DateTime.Now,
                                            IsCompleted = true,
                                            AppointmentRef = Guid.NewGuid(),
                                            SelectedServiceName = "TODO",
                                            ClientContact = "TODO",
                                            RegisteredTimestamp = DateTime.Now };
        }

        [NonAction]
        public async Task<Guid?> GetPreappointmentGuidAsync()
        {
            Guid? guid = HttpContext.Items["RegisterAppointmentGuid"] as Guid?;

            if(guid is null)
            {
                throw new InvalidOperationException("Missing/Invalid Register Appointment header");
            }

            return guid;
        }

    }
}

