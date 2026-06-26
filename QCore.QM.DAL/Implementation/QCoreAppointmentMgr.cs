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
        private readonly IQCoreAppointmentSettingMgr _apptSettingMgr;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly IQCoreServiceMgr _serviceMgr;

        public QCoreAppointmentMgr(QCoreContext context, ILogger<QCoreAppointmentMgr> logger, IQCoreAppointmentSettingMgr apptSettingMgr, INodaClock clock, IQCoreQueueMgr queueMgr, IQCoreServiceMgr serviceMgr)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _apptSettingMgr = apptSettingMgr;
            _queueMgr = queueMgr;
            _serviceMgr = serviceMgr;
        }


        public async Task<bool> CanCheckinAsync(Appointment appt)
        {
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(appt.Service);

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
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(appt.Service);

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
            var setting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(appt.Service);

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

        public async Task<AppointmentReservation> CreateNewReservation(Service service, DateTime timeslot, string contact)
        {
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(service);

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var dayAppointments = new Dictionary<DateTime, int>();
                var timeslotUtc = _clock.ToInstant(timeslot)!.Value;
                var timeslotLocal = _clock.ToLocal(timeslotUtc)!.Value;

                await ValidateReservation(service, appointmentSetting, timeslotLocal);
                await CancelActiveReservationsForContactWithoutSaving(contact);

                var newAppointmentReservation = new AppointmentReservation
                {
                    TimeslotUTC = timeslotUtc,
                    ServiceId = service.Id,
                    ClientContact = contact,
                    CreateTimestampUTC = _clock.Now,
                    ExpiryTimestampUTC = _clock.Now.PlusMinutes(30),
                    IsConfirmed = false,
                    ConfirmedTimestampUTC = null,
                    IsCanceled = false,
                    CanceledTimestampUTC = null,
                    AppointmentReservationTypeId = (int)AppointmentReservationTypeEnum.Create
                };

                var entity = await _context.AppointmentReservations.AddAsync(newAppointmentReservation);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return entity.Entity;
            }

        }

        public async Task<AppointmentReservation> CreateEditReservation(Guid apptGuid, Service service, DateTime timeslot)
        {
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(service);

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var dayAppointments = new Dictionary<DateTime, int>();
                var timeslotUtc = _clock.ToInstant(timeslot)!.Value;
                var timeslotLocal = _clock.ToLocal(timeslotUtc)!.Value;

                await ValidateReservation(service, appointmentSetting, timeslotLocal);

                Appointment appt = await GetAsync(apptGuid);
                await CancelActiveReservationsForContactWithoutSaving(appt.ClientContact);

                var newAppointmentReservation = new AppointmentReservation
                {
                    TimeslotUTC = timeslotUtc,
                    ServiceId = service.Id,
                    ClientContact = appt.ClientContact,
                    CreateTimestampUTC = _clock.Now,
                    ExpiryTimestampUTC = _clock.Now.PlusMinutes(30),
                    IsConfirmed = false,
                    ConfirmedTimestampUTC = null,
                    IsCanceled = false,
                    CanceledTimestampUTC = null,
                    AppointmentId = appt.Id,
                    AppointmentReservationTypeId = (int)AppointmentReservationTypeEnum.Edit
                };

                var entity = await _context.AppointmentReservations.AddAsync(newAppointmentReservation);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return entity.Entity;
            }
        }

        public async Task<AppointmentReservation> GetReservationAsync(Guid reservationGuid, bool asTracking = false)
        {
            var query = _context.AppointmentReservations
                                    .Include(ar => ar.Service)
                                    .Include(ar => ar.Appointment)
                                    .Include(ar => ar.AppointmentReservationType)
                                    .Where(a => a.Guid == reservationGuid);

            if (asTracking)
                query = query.AsTracking();

            var reservation = await query.SingleOrDefaultAsync();

            if(reservation == null)
                throw new ArgumentException("Reservation cannot be found", nameof(reservation));

            return reservation;
        }

        public async Task<Appointment> ConfirmReservationAndSaveAsync(AppointmentReservation r)
        {
            var reservation = await GetReservationAsync(r.Guid, asTracking: true);

            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(reservation.Service);

            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var now = _clock.Now;

                if (reservation.IsConfirmed)
                {
                    throw new ArgumentException("Reservation has already been confirmed", nameof(reservation));
                }

                if (reservation.IsCanceled)
                {
                    throw new ArgumentException("Reservation has been canceled due to a change in selection of timeslot or other factors.", nameof(reservation));
                }

                if (reservation.ExpiryTimestampUTC < now)
                {
                    throw new ArgumentException("Reservation has already expired", nameof(reservation));
                }


                Appointment resultAppt;

                if(reservation.AppointmentReservationTypeId == (int) AppointmentReservationTypeEnum.Create)
                {
                    resultAppt = await CreateAppointmentAsync(reservation.Service, reservation.TimeslotUTC, reservation.ClientContact);
                    reservation.Appointment = resultAppt;
                }
                else
                {
                    resultAppt = await EditAppointmentAsync(reservation.Appointment!.Guid, reservation.Service, reservation.TimeslotUTC);
                    reservation.AppointmentId = resultAppt.Id;
                }

                reservation.ConfirmedTimestampUTC = now;
                reservation.IsConfirmed = true;
                _context.AppointmentReservations.Update(reservation);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return resultAppt;
            }
        }



        public async Task<Appointment> CreateAppointmentAsync(Service service, Instant timeslotInstant, string contact)
        {
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(service);

            var dayAppointments = new Dictionary<DateTime, int>();
            var timeslotLocal = _clock.ToLocal(timeslotInstant)!.Value;

            var newAppointment = new Appointment
            {
                TimeslotUTC = timeslotInstant,
                ServiceId = service.Id,
                ClientContact = contact,
                CreateTimestampUTC = _clock.Now,
                CheckinTimestampUTC = null,
                IsCheckedIn = false,
                CanceledTimestampUTC = null,
                IsCanceled = false,
            };

            var entity = await _context.Appointments.AddAsync(newAppointment);

            return entity.Entity;
        }

        public async Task<Appointment> EditAppointmentAsync(Guid apptGuid, Service service, Instant timeslotInstant)
        {
            var appointmentSetting = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(service);

            var dayAppointments = new Dictionary<DateTime, int>();
            var timeslotLocal = _clock.ToLocal(timeslotInstant)!.Value;

            var appt = await RetrieveAppointmentAsync(apptGuid, asTracking: true);

            appt.ServiceId = service.Id;
            appt.TimeslotUTC = timeslotInstant;
            //Change of contact is disallowed

            var entity = _context.Appointments.Update(appt);

            return entity.Entity;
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
            var apptSettings = await _apptSettingMgr.RetrieveAppropriateSettingsAsync(service);

            return await GetOpenAppointmentSlots(service, apptSettings);
        }

        private async Task<RegisterAppointmentOpenTimeslotsDto> GetOpenAppointmentSlots(Service service, AppointmentSetting setting)
        {
            RegisterAppointmentOpenTimeslotsDto result = new RegisterAppointmentOpenTimeslotsDto();

            var todayDate = _clock.LocalNow.Date;
            var todayTime = _clock.LocalNow;
            var startDate = todayDate.PlusDays(setting.BlockOutDays!.Value);
            var endDate = todayDate.PlusDays(setting.AvailableDaysAhead!.Value - 1);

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

                    if(calculatedTimeslot < todayTime)
                    {
                        //Timing for appointment has already passed
                        //Ignore this timeslot
                        continue;
                    }

                    var existingApptCount = await CountNumberOfPreexistingAppointmentsAsync(service, calculatedTimeslot, setting);
                    var availableSlots = Math.Max(setting.AppointmentPerSlot.Value - existingApptCount, 0);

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

        private async Task<List<AppointmentReservation>> GetActiveAppointmentReservationsForContact(string contact)
        {
            var now = _clock.Now;
            var activeReservations = await _context.AppointmentReservations
                                                .AsTracking()
                                                .Where(a => a.ClientContact == contact &&
                                                            !a.IsConfirmed &&
                                                            !a.IsCanceled &&
                                                            a.ExpiryTimestampUTC > now)
                                                .ToListAsync();

            return activeReservations;
        }

        private async Task<List<AppointmentReservation>> CancelActiveReservationsForContactWithoutSaving(string contact)
        {
            var now = _clock.Now;
            var activeReservations = await GetActiveAppointmentReservationsForContact(contact);

            foreach(var r in activeReservations)
            {
                r.IsCanceled = true;
                r.CanceledTimestampUTC = now;
            }

            return activeReservations;
        }


        private bool IsTimeslotDateValidForAppointmentCreation(LocalDate timeslotDate, AppointmentSetting setting)
        {
            switch (timeslotDate.DayOfWeek)
            {
                case IsoDayOfWeek.Monday:
                    if (setting.FilterMondays!.Value) return false;
                    break;
                case IsoDayOfWeek.Tuesday:
                    if (setting.FilterTuesdays!.Value) return false;
                    break;
                case IsoDayOfWeek.Wednesday:
                    if (setting.FilterWednesdays!.Value) return false;
                    break;
                case IsoDayOfWeek.Thursday:
                    if (setting.FilterThursdays!.Value) return false;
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
            var occupiedSlotsCount = await CountNumberOfPreexistingAppointmentsAsync(service, timeslot, setting);

            return (occupiedSlotsCount) >= setting.AppointmentPerSlot;
        }

        private async Task<int> CountNumberOfPreexistingAppointmentsAsync(Service service, LocalDateTime timeslot, AppointmentSetting setting)
        {
            //Only grab appointments that fall within the same day as timeslot
            var now = _clock.Now;
            var timeslotUtcStartInstant = _clock.ToInstant(timeslot)!.Value;
            var timeslotUtcEndInstant = timeslotUtcStartInstant.PlusMinutes(setting.IntervalMins!.Value);

            var timeslotsCount = await _context.Appointments
                                                .Where(a => a.ServiceId == service.Id &&
                                                            !a.IsCanceled &&
                                                            a.TimeslotUTC >= timeslotUtcStartInstant &&
                                                            a.TimeslotUTC < timeslotUtcEndInstant)
                                                .CountAsync();

            var reservationCount = await _context.AppointmentReservations
                                                .Where(a => a.ServiceId == service.Id &&
                                                            !a.IsConfirmed && 
                                                            !a.IsCanceled && 
                                                            a.ExpiryTimestampUTC > now && 
                                                            a.TimeslotUTC >= timeslotUtcStartInstant &&
                                                            a.TimeslotUTC < timeslotUtcEndInstant)
                                                .CountAsync();


            return timeslotsCount + reservationCount;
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
                                        .Include(x => x.AppointmentReservations)
                                            .ThenInclude(y => y.AppointmentReservationType)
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

        private async Task ValidateReservation(Service service, AppointmentSetting appointmentSetting, LocalDateTime timeslotLocal)
        {
            if (timeslotLocal == null)
            {
                throw new ArgumentException("Invalid timeslot provided", nameof(timeslotLocal));
            }

            if (timeslotLocal < _clock.LocalNow)
            {
                throw new ArgumentException("Invalid timeslot provided", nameof(timeslotLocal));
            }

            if (!service.AllowAppointments)
            {
                throw new ArgumentException("Chosen service does not allow appointments", nameof(service));
            }

            if (!IsTimeslotTimeValidForAppointmentCreation(timeslotLocal.TimeOfDay, appointmentSetting))
            {
                throw new ArgumentException("Invalid timeslot provided", nameof(timeslotLocal));
            }

            if (!IsTimeslotDateValidForAppointmentCreation(timeslotLocal.Date, appointmentSetting))
            {
                throw new ArgumentException("Invalid timeslot provided", nameof(timeslotLocal));
            }

            if (await IsTimeslotAlreadyFullCreationAsync(service, timeslotLocal, appointmentSetting))
            {
                throw new AppointmentTimeslotIsFullException("Selected Timeslot is already full!");
            }
        }
    }
}
