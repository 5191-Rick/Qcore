using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.OpenApi.Validations.Rules;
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
        private readonly IQCoreAppointmentMgr _apptMgr;
        private readonly INodaClock _clock;
        private readonly IHubContext<DisplayHub, IDisplayHub> _displayHub;

        public AppointmentController( 
                                        IJwtTokenMgr jwtMgr,
                                        IQCoreAuditMgr auditMgr,
                                        IQCoreServiceMgr serviceMgr,
                                        IOtpMgr otpMgr,
                                        IQCoreAppointmentMgr apptMgr,
                                        IMapper mapper,
                                        INodaClock clock,
                                        IHubContext<DisplayHub, IDisplayHub> displayHub)
        {
            _jwtMgr = jwtMgr;
            _mapper = mapper;
            _serviceMgr = serviceMgr;
            _otpMgr = otpMgr;   
            _clock = clock;
            _apptMgr = apptMgr;
            _auditMgr = auditMgr;
            _displayHub = displayHub;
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
            claims.Add(Tuple.Create(ManageAppointmentActionFilter.ManageAppointmentContactClaimName, otp.Contact));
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
        public async Task<List<AppointmentDto>> GetActiveAppointments([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header)
        {
            var contact = await GetManageAppointmentClientContactFromHeaderAsync();

            var apptList =  await _apptMgr.GetActiveListAsync(contact);

            var dtoList = _mapper.Map<List<AppointmentDto>>(apptList);

            return dtoList;
        }


        [HttpGet("GetAppointmentServiceList")]
        [ManageAppointmentActionFilter]
        public async Task<List<QCoreServiceDto>> GetAppointmentServiceList([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header)
        {
            var list = await _serviceMgr.GetAppointmentServiceListAsync();

            var dtoList = _mapper.Map<List<QCoreServiceDto>>(list);

            return dtoList;
        }

        [HttpGet("GetOpenAppointmentList")]
        [ManageAppointmentActionFilter]
        public async Task<RegisterAppointmentOpenTimeslotsDto> GetOpenAppointmentList([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header, 
                                                                                      Guid serviceGuid)
        {
            var service = await _serviceMgr.GetAsync(serviceGuid);

            return await _apptMgr.GetAvailableTimeslots(service);
        }

        [HttpPost("CreateReservation")]
        [ManageAppointmentActionFilter]
        public async Task<ActionResult<AppointmentReservationDto>> CreateReservation([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header, 
                                                                          ReserveAppointmentForCreationDto input)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, ReserveAppointmentForCreationDto>(WebAudit.CreateInstance("Attempting to create a reservation for appointment...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Appointment, null), input);

            var service = await _serviceMgr.GetAsync(input.ServiceGuid);
            string contact = await GetManageAppointmentClientContactFromHeaderAsync();

            var appt = await _apptMgr.CreateNewReservation(service, input.Timeslot, contact);
            var dto = _mapper.Map<AppointmentReservationDto>(appt);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, AppointmentReservationDto>(WebAudit.CreateInstance("Reservation has been created.", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null), dto);

            return dto;
        }


        [HttpPost("CreateEditReservation")]
        [ManageAppointmentActionFilter]
        public async Task<ActionResult<AppointmentReservationDto>> CreateEditReservation([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header, 
                                                                          ReserveAppointmentForEditDto input)
        {
            await _auditMgr.RecordDataForCreationAuditAsyncAndSaveAsync<WebAudit, ReserveAppointmentForEditDto>(WebAudit.CreateInstance("Attempting to create a reservation for editing an appointment...", AuditTypeEnum.CreationData, _clock, ModuleEnum.Appointment, null), input);

            var service = await _serviceMgr.GetAsync(input.ServiceGuid);
            string contact = await GetManageAppointmentClientContactFromHeaderAsync();

            var appt = await _apptMgr.CreateEditReservation(input.AppointmentGuid, service, input.Timeslot, contact);
            var dto = _mapper.Map<AppointmentReservationDto>(appt);

            await _auditMgr.RecordCreatedActivityAuditAndSaveAsync<WebAudit, AppointmentReservationDto>(WebAudit.CreateInstance("Reservation has been created.", AuditTypeEnum.Create, _clock, ModuleEnum.Appointment, null), dto);

            return dto;
        }

        [HttpPost("GetReservationDetails")]
        [ManageAppointmentActionFilter]
        public async Task<ActionResult<AppointmentReservationDto>> GetReservationDetails([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header, 
                                                                                         Guid reservationGuid)
        {
            var reservation = await _apptMgr.GetReservationAsync(reservationGuid);
            var dto = _mapper.Map<AppointmentReservationDto>(reservation);

            return dto;
        }

        [HttpPost("ConfirmReservation")]
        [ManageAppointmentActionFilter]
        public async Task<ActionResult<AppointmentDto>> ConfirmReservation([FromHeader(Name = ManageAppointmentActionFilter.HeaderName)]string header, 
                                                                           Guid reservationGuid)
        {
            var reservation = await _apptMgr.GetReservationAsync(reservationGuid);
            if (reservation.ClientContact != await GetManageAppointmentClientContactFromHeaderAsync())
            {
                return BadRequest("Invalid token used to confirm appointment reservation");
            }

            var appt = await _apptMgr.ConfirmReservationAndSaveAsync(reservation);
            var dto = _mapper.Map<AppointmentDto>(appt);

            return dto;
        }

        [HttpGet("GetAppointmentJwt")]
        public async Task<ActionResult<string>> GetAppointmentDetails(Guid apptGuid)
        {
            var appt = await _apptMgr.GetAsync(apptGuid);
            var claims = new List<Tuple<string, string>>();
            claims.Add(Tuple.Create(AppointmentActionFilter.AppointmentIdClaimName, appt.Id.ToString()));
            var jwtStr = await _jwtMgr.CreateJwtTokenAsync(claims, NodaTime.Duration.FromHours(12));

            RegisterAppointmentConfirmAppointmentResponseDto response = new RegisterAppointmentConfirmAppointmentResponseDto
            {
                AppointmentJwt = jwtStr,
            };

            return jwtStr;
        }

        [HttpGet("GetAppointmentDetails")]
        [AppointmentActionFilter]
        public async Task<ActionResult<AppointmentDto>> GetAppointmentDetails([FromHeader(Name = AppointmentActionFilter.HeaderName)]string header)
        {
            var appt = await GetAppointmentFromHeaderAsync();

            var dto = _mapper.Map<AppointmentDto>(appt);

            return dto;
        }

        [HttpPost("CheckinAppointment")]
        [AppointmentActionFilter]
        public async Task<ActionResult<QCoreQueueDto>> CheckinAppointment([FromHeader(Name = AppointmentActionFilter.HeaderName)]string header)
        {
            var appt = await GetAppointmentFromHeaderAsync();

            var queue = await _apptMgr.CheckinAsync(appt.Guid);
            var dto = _mapper.Map<QCoreQueueDto>(queue);
            await _displayHub.Clients.All.QueueCreated(queue.QueueNumber);
            return dto;
        }

        [HttpPost("CancelAppointment")]
        [AppointmentActionFilter]
        public async Task<ActionResult<AppointmentDto>> CancelAppointment([FromHeader(Name = AppointmentActionFilter.HeaderName)]string header)
        {
            var appt = await GetAppointmentFromHeaderAsync();

            var canceledAppt = await _apptMgr.CancelAppointmentAsync(appt.Guid);
            var dto = _mapper.Map<AppointmentDto>(canceledAppt);

            return dto;
        }

        [NonAction]
        public async Task<string?> GetManageAppointmentClientContactFromHeaderAsync()
        {
            string? clientContact = HttpContext.Items[ManageAppointmentActionFilter.ManageAppointmentContactResultName] as string;

            if(clientContact is null)
            {
                throw new InvalidOperationException("Missing/Invalid Manage Appointment Client Contact header");
            }

            return clientContact;
        }

        [NonAction]
        public async Task<Appointment> GetAppointmentFromHeaderAsync()
        {
            Appointment? appt = HttpContext.Items[AppointmentActionFilter.AppointmentResultName] as Appointment;

            if(appt is null)
            {
                throw new InvalidOperationException("Missing/Invalid Appointment header");
            }

            return appt;
        }

    }
}

