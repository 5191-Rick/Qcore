using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QCore.QM.DTO.DataModel;
using QCore.QM.Common.Exceptions;
using QCore.QM.Common.Helper;
using PhoneNumbers;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreAppointmentMgr : IQCoreAppointmentMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreAppointmentMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IQCoreServiceMgr _serviceMgr;

        public QCoreAppointmentMgr(QCoreContext context, ILogger<QCoreAppointmentMgr> logger, IConfiguration configuration, INodaClock clock, IQCoreQueueMgr queueMgr, IQCoreServiceMgr serviceMgr)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _configuration = configuration;
            _queueMgr = queueMgr;
            _serviceMgr = serviceMgr;
        }


        public async Task<bool> CanCheckinAsync(Appointment appt)
        {
            var appointmentSetting = await RetrieveAppropriateSettingsAsync(appt.Service);

            return !appt.IsCheckedIn &&
                   !appt.IsCanceled &&
                   !IsItTooEarlyToCheckIn(appt, appointmentSetting) &&
                   !IsItTooLateToCheckIn(appt, appointmentSetting);
        }

        public async Task<bool> CanBeCanceledAsync(Appointment appt)
        {
            var localDate = _clock.LocalNow.Date;

            return !appt.IsCheckedIn &&
                   !appt.IsCanceled &&
                   _clock.ToLocal(appt.TimeslotUTC)!.Value.Date > localDate;
        }

        public async Task<bool> IsLateForAppointmentAsync(Appointment appt)
        {
            var appointmentSetting = await RetrieveAppropriateSettingsAsync(appt.Service);

            var now = _clock.Now;

            return !appt.IsCheckedIn && //If already checked in/canceled, then client is no longer late
                   !appt.IsCanceled &&
                    IsItTooLateToCheckIn(appt, appointmentSetting);
        }

        public async Task<Appointment> CancelAppointmentAsync(Guid apptGuid)
        {
            var appt = await RetrieveAppointmentAsync(apptGuid, asTracking: true);

            if (!await CanBeCanceledAsync(appt))
            {
                throw new InvalidOperationException("Appointment can no longer be canceled.");
            }

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                appt.IsCanceled = true;
                appt.CanceledTimestampUTC = _clock.Now;

                var entity = _context.Update(appt);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return appt;
            }
        }


        public async Task<Queue> CheckinAsync(Guid apptGuid)
        {
            _logger.LogTrace($"Appointment {apptGuid} is checking in...");

            var appt = await RetrieveAppointmentAsync(apptGuid, asTracking: true);
            var setting = await RetrieveAppropriateSettingsAsync(appt.Service);

            //Check and make sure appt is allowed to check in
            if (appt.IsCheckedIn)
            {
                throw new AppointmentAlreadyCheckedInException("Appointment was already checked in.");
            }

            if (appt.IsCanceled)
            {
                throw new AppointmentCheckInWhenCanceledException("Appointment was canceled.");
            }

            if (IsItTooEarlyToCheckIn(appt, setting))
            {
                throw new AppointmentCheckInTooEarlyException("It is too early to check in.");
            }

            if (IsItTooLateToCheckIn(appt, setting))
            {
                throw new AppointmentCheckInTooLateException("Appointment time has passed.");
            }

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(appt.Service);

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var queue = await _queueMgr.CreateQueueViaAppointmentCheckinAsync(appt, nextQueueNum, "");

                appt.IsCheckedIn = true;
                appt.CheckinTimestampUTC = _clock.Now;

                var entity = _context.Update(appt);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return queue;
            }
        }

        public async Task<Appointment> CreateAppointment(Service service, DateTime timeslot, string contact)
        {
            var appointmentSetting = await RetrieveAppropriateSettingsAsync(service);

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var dayAppointments = new Dictionary<DateTime, int>();
                var timeslotLocal = _clock.ToLocal(_clock.ToInstant(timeslot));

                if(timeslotLocal == null)
                {
                    throw new ArgumentException("Invalid timeslot provided", nameof(timeslot));
                }

                if(!service.AllowAppointments)
                {
                    throw new ArgumentException("Chosen service does not allow appointments", nameof(service));
                }

                if(!IsTimeslotTimeValidForAppointmentCreation(timeslotLocal!.Value.TimeOfDay, appointmentSetting))
                {
                    throw new ArgumentException("Invalid timeslot provided", nameof(timeslot));
                }

                if(!IsTimeslotDateValidForAppointmentCreation(timeslotLocal!.Value.Date, appointmentSetting))
                {
                    throw new ArgumentException("Invalid timeslot provided", nameof(timeslot));
                }

                if(await IsTimeslotAlreadyFullCreationAsync(service, timeslotLocal!.Value, appointmentSetting))
                {
                    throw new AppointmentTimeslotIsFullException("Selected Timeslot is already full!");
                }

                LocalDateTime localTimeSlot = LocalDateTime.FromDateTime(timeslot);
                var newAppointment = new Appointment
                {
                    TimeslotUTC = _clock.ToInstant(localTimeSlot).GetValueOrDefault(),
                    ServiceId = service.Id,
                    ClientContact = contact,
                    CreateTimestampUTC = _clock.Now,
                    CheckinTimestampUTC = null,
                    IsCheckedIn = false,
                    CanceledTimestampUTC = null,
                    IsCanceled = false,
                };

                var entity = await _context.Appointments.AddAsync(newAppointment);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return entity.Entity;
            }
        }

        public async Task<List<Appointment>> GetActiveListAsync(string? contact)
        {
            var utcCutoffInstant = _clock.ToInstant(_clock.LocalNow.Date.AtMidnight());

            var queryString = _context.Appointments
                                        .Include(x => x.Service)
                                        .Where(x => !x.IsCanceled && !x.IsCheckedIn && x.TimeslotUTC >= utcCutoffInstant)
                                        .AsQueryable();

            if (contact != null)
                queryString = queryString.Where(a => a.ClientContact.Contains(contact));


            var apptList = await queryString.ToListAsync();

            return apptList;
        }


        public async Task<Appointment> GetAsync(long id)
        {
            var appt = await RetrieveAppointmentAsync(id);

            return appt;
        }

        public async Task<Appointment> GetAsync(Guid guid)
        {
            var appt = await RetrieveAppointmentAsync(guid);

            return appt;
        }

        public async Task<RegisterAppointmentOpenTimeslotsDto> GetAvailableTimeslots(Service service)
        {
            var apptSettings = await RetrieveAppropriateSettingsAsync(service);

            return await GetOpenAppointmentSlots(service, apptSettings);
        }

        private async Task<AppointmentSetting> RetrieveAppropriateSettingsAsync(Service? service)
        {
            AppointmentSetting resultSetting = await _context.AppointmentSettings.SingleAsync(a => a.IsGlobalSetting);

            if (service != null)
            {
                var serviceAppointmentSetting = await _context.AppointmentSettings.SingleOrDefaultAsync(a => a.ServiceId == service.Id);

                if (serviceAppointmentSetting != null)
                {
                    resultSetting.AppointmentPerSlot = serviceAppointmentSetting.AppointmentPerSlot ?? resultSetting.AppointmentPerSlot;
                    resultSetting.IntervalMins = serviceAppointmentSetting.IntervalMins ?? resultSetting.IntervalMins;
                    resultSetting.EarlyThresholdMins = serviceAppointmentSetting.EarlyThresholdMins ?? resultSetting.EarlyThresholdMins;
                    resultSetting.LateThresholdMins = serviceAppointmentSetting.LateThresholdMins ?? resultSetting.LateThresholdMins;
                    resultSetting.AvailableDaysAhead = serviceAppointmentSetting.AvailableDaysAhead ?? resultSetting.AvailableDaysAhead;
                    resultSetting.BlockOutDays = serviceAppointmentSetting.BlockOutDays ?? resultSetting.BlockOutDays;
                    resultSetting.StartTimeSG = serviceAppointmentSetting.StartTimeSG ?? resultSetting.StartTimeSG;
                    resultSetting.TimeslotNumber = serviceAppointmentSetting.TimeslotNumber ?? resultSetting.TimeslotNumber;

                    //Filters
                    resultSetting.FilterMondays = serviceAppointmentSetting.FilterMondays ?? resultSetting.FilterMondays;
                    resultSetting.FilterTuedays = serviceAppointmentSetting.FilterTuedays ?? resultSetting.FilterTuedays;
                    resultSetting.FilterWednesdays = serviceAppointmentSetting.FilterWednesdays ?? resultSetting.FilterWednesdays;
                    resultSetting.FilterThurdays = serviceAppointmentSetting.FilterThurdays ?? resultSetting.FilterThurdays;
                    resultSetting.FilterFridays = serviceAppointmentSetting.FilterFridays ?? resultSetting.FilterFridays;
                    resultSetting.FilterSaturdays = serviceAppointmentSetting.FilterSaturdays ?? resultSetting.FilterSaturdays;
                    resultSetting.FilterSundays = serviceAppointmentSetting.FilterSundays ?? resultSetting.FilterSundays;
                }
            }

            return resultSetting;
        }

        private async Task<RegisterAppointmentOpenTimeslotsDto> GetOpenAppointmentSlots(Service service, AppointmentSetting setting)
        {
            RegisterAppointmentOpenTimeslotsDto result = new RegisterAppointmentOpenTimeslotsDto();

            var today = _clock.LocalNow.Date;
            var startDate = today.PlusDays(setting.BlockOutDays!.Value);
            var endDate = today.PlusDays(setting.AvailableDaysAhead!.Value - 1);

            result.StartDateRange = startDate.ToDateOnly().ToDateTime(TimeOnly.MinValue);
            result.EndDateRange = endDate.ToDateOnly().ToDateTime(TimeOnly.MinValue);

            for (var currDate = startDate; currDate <= endDate; currDate = currDate.PlusDays(1))
            {
                if(!IsTimeslotDateValidForAppointmentCreation(currDate, setting))
                {
                    continue;
                }

                RegisterAppointmentTimeslotDateDto dateTimeslots = new RegisterAppointmentTimeslotDateDto
                {
                    Date = currDate.ToDateTimeUnspecified(),
                    OpenTimeSlots = new List<RegisterAppointmentTimeslotDto>()
                };

                var startingTimeslot = currDate.At(setting.StartTimeSG!.Value);
                for (var i = 0; i < setting.TimeslotNumber; i++)
                {
                    RegisterAppointmentTimeslotDto timeslot = new RegisterAppointmentTimeslotDto();

                    var calculatedTimeslot = startingTimeslot.PlusMinutes(setting.IntervalMins!.Value * i);

                    var existingApptCount = await CountNumberOfPreexistingAppointmentsAsync(service, calculatedTimeslot, setting);
                    var availableSlots = setting.AppointmentPerSlot.Value - existingApptCount;

                    if (availableSlots > 0)
                    {
                        timeslot.Timestamp = calculatedTimeslot.ToDateTimeUnspecified();
                        timeslot.AvailableSlots = availableSlots;
                    }

                    if (timeslot.AvailableSlots > 0)
                    {
                        dateTimeslots.OpenTimeSlots.Add(timeslot);
                    }
                }

                if(dateTimeslots.OpenTimeSlots.Count > 0)
                {
                    result.OpenTimeSlotDates.Add(dateTimeslots);
                }
            }

            return result;
        }
        private bool IsTimeslotTimeValidForAppointmentCreation(LocalTime timeslotTime, AppointmentSetting setting)
        {
            //Check if provided timeslot is valid (calculatable via appointment settings)
            var calculatedTimeslot = setting.StartTimeSG!.Value;
            bool validTimeslotFound = false;

            for (var i = 0; i < setting.TimeslotNumber; i++)
            {
                if(calculatedTimeslot.Equals(timeslotTime))
                {
                    validTimeslotFound = true; 
                    break;
                }

                calculatedTimeslot = calculatedTimeslot.PlusMinutes(setting.IntervalMins!.Value);
            }

            return validTimeslotFound;
        }

        private bool IsTimeslotDateValidForAppointmentCreation(LocalDate timeslotDate, AppointmentSetting setting)
        {
            switch (timeslotDate.DayOfWeek)
            {
                case IsoDayOfWeek.Monday:
                    if (setting.FilterMondays!.Value) return false;
                    break;
                case IsoDayOfWeek.Tuesday:
                    if (setting.FilterTuedays!.Value) return false;
                    break;
                case IsoDayOfWeek.Wednesday:
                    if (setting.FilterWednesdays!.Value) return false;
                    break;
                case IsoDayOfWeek.Thursday:
                    if (setting.FilterThurdays!.Value) return false;
                    break;
                case IsoDayOfWeek.Friday:
                    if (setting.FilterFridays!.Value) return false;
                    break;
                case IsoDayOfWeek.Saturday:
                    if (setting.FilterSaturdays!.Value) return false;
                    break;
                case IsoDayOfWeek.Sunday:
                    if (setting.FilterSundays!.Value) return false;
                    break;
            }

            //Check boundaries
            var today = _clock.LocalNow.Date;
            if(timeslotDate < today.PlusDays(setting.BlockOutDays!.Value) || 
               timeslotDate > today.PlusDays(setting.AvailableDaysAhead!.Value))
            {
                return false;
            }

            return true;
        }

        private async Task<bool> IsTimeslotAlreadyFullCreationAsync(Service service, LocalDateTime timeslot, AppointmentSetting setting)
        {
            //Only grab appointments that fall within the same day as timeslot
            var today = _clock.LocalNow.Date;
            var timeslotUtcStartInstant = _clock.ToInstant(timeslot)!.Value;
            var timeslotUtcEndInstant = timeslotUtcStartInstant.PlusDays(1);

            var timeslotsCount = await _context.Appointments
                        .Where(a => a.ServiceId == service.Id && 
                                    !a.IsCanceled && 
                                    a.TimeslotUTC >= timeslotUtcStartInstant &&
                                    a.TimeslotUTC <= timeslotUtcEndInstant)
                        .GroupBy(a => a.TimeslotUTC)
                        .Select(g => new { Timeslot = _clock.ToLocal(g.Key), Count = g.Count() }).ToListAsync();

            //Count number of appointments that clashes with provided timeslot, and check against count
            var startTimeslot = timeslot;
            var endTimeslot = timeslot.PlusMinutes(setting.IntervalMins!.Value);

            var clashingTimeslotsCount =  timeslotsCount.Where(t => t.Timeslot < endTimeslot && 
                                                                    t.Timeslot.Value.PlusMinutes(setting.IntervalMins.Value) > startTimeslot)
                                                        .Sum(a => a.Count);

            return clashingTimeslotsCount > setting.AppointmentPerSlot;
        }

        private async Task<int> CountNumberOfPreexistingAppointmentsAsync(Service service, LocalDateTime timeslot, AppointmentSetting setting)
        {
            //Only grab appointments that fall within the same day as timeslot
            var today = _clock.LocalNow.Date;
            var timeslotUtcStartInstant = _clock.ToInstant(timeslot)!.Value;
            var timeslotUtcEndInstant = timeslotUtcStartInstant.PlusMinutes(setting.IntervalMins!.Value);

            var timeslotsCount = await _context.Appointments
                                                .Where(a => a.ServiceId == service.Id &&
                                                            !a.IsCanceled &&
                                                            a.TimeslotUTC >= timeslotUtcStartInstant  &&
                                                            a.TimeslotUTC < timeslotUtcEndInstant)
                                                .CountAsync();

            return timeslotsCount;
        }

        private bool IsItTooEarlyToCheckIn(Appointment appt, AppointmentSetting setting)
        {
            //Only grab appointments that fall within the same day as timeslot
            if(_clock.Now < appt.TimeslotUTC.PlusMinutes(-setting.EarlyThresholdMins!.Value))
            {
                return true;
            }

            return false;
        }

        private bool IsItTooLateToCheckIn(Appointment appt, AppointmentSetting setting)
        {
            //Only grab appointments that fall within the same day as timeslot
            if(_clock.Now >= appt.TimeslotUTC.PlusMinutes(setting.LateThresholdMins!.Value))
            {
                return true;
            }

            return false;
        }

        protected virtual async Task<Appointment> RetrieveAppointmentAsync(Guid guid, bool asTracking = false)
        {
            return await RetrieveAppointmentHelper(guid, null, asTracking);
        }

        protected virtual async Task<Appointment> RetrieveAppointmentAsync(long id, bool asTracking = false)
        {
            return await RetrieveAppointmentHelper(null, id, asTracking);
        }

        protected virtual async Task<Appointment> RetrieveAppointmentHelper(Guid? guid, long? id, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Appointments
                                        .Include(x => x.Service)
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var queue = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);

            if(queue == null)
            {
                var errorMsg = $"Unable to find appointment with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            return queue;
        }
    }
}
