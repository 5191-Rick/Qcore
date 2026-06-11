using Microsoft.Extensions.Configuration;
using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class AppointmentTestHelper
    {

        public static readonly Instant DefaultInstant = Instant.FromUtc(2025, 4, 23, 2, 0);

        private sealed class FixedClock : IClock
        {
            private readonly Instant _instant;
            public FixedClock(Instant instant) => _instant = instant;
            public Instant GetCurrentInstant() => _instant;
        }

        public static INodaClock CreateRealClock(Instant? instant = null)
        {
            return new NodaClock(new FixedClock(instant ?? DefaultInstant));
        }

        public readonly record struct AppointmentStack(
            QCoreAppointmentMgr AppointmentMgr,
            QCoreAppointmentSettingMgr SettingMgr,
            QCoreServiceMgr ServiceMgr,
            QCoreQueueMgr QueueMgr,
            INodaClock Clock);

        public static AppointmentStack CreateAppointmentStack(QCoreContext context, Instant? instant = null)
        {
            JwtTestHelper.EnsureReferenceData(context);
            QueueTestHelper.SeedDefaultStatuses(context);

            var clock = CreateRealClock(instant);
            IConfiguration configuration = JwtTestHelper.CreateMockConfiguration();

            var queueStatusMgr = new QCoreQueueStatusMgr(
                context, QueueTestHelper.CreateMockLogger<QCoreQueueStatusMgr>().Object);
            var queueMgr = new QCoreQueueMgr(
                context,
                queueStatusMgr,
                QueueTestHelper.CreateMockLogger<QCoreQueueMgr>().Object,
                clock);
            var serviceMgr = new QCoreServiceMgr(
                context, QueueTestHelper.CreateMockLogger<QCoreServiceMgr>().Object);

            var settingMgr = new QCoreAppointmentSettingMgr(
                context,
                QueueTestHelper.CreateMockLogger<QCoreAppointmentSettingMgr>().Object,
                configuration,
                clock,
                queueMgr,
                serviceMgr);

            var apptMgr = new QCoreAppointmentMgr(
                context,
                QueueTestHelper.CreateMockLogger<QCoreAppointmentMgr>().Object,
                settingMgr,
                clock,
                queueMgr,
                serviceMgr);

            return new AppointmentStack(apptMgr, settingMgr, serviceMgr, queueMgr, clock);
        }

        public static async Task<Service> SeedAppointmentServiceAsync(
            QCoreContext context,
            string name = "Appointments",
            string prefix = "AP")
        {
            var service = new Service
            {
                Guid = Guid.NewGuid(),
                Name = name,
                QueuePrefix = prefix,
                QueueStartRange = "0001",
                QueueEndRange = "0099",
                AllowAppointments = true,
                IsDeleted = false
            };

            await context.Services.AddAsync(service);
            await context.SaveChangesAsync();
            return service;
        }

        public static async Task<Appointment> SeedAppointmentAsync(
            QCoreContext context,
            Service service,
            Instant timeslotUtc,
            string contact = "91234567",
            bool isCheckedIn = false,
            bool isCanceled = false)
        {
            var appt = new Appointment
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                ClientContact = contact,
                TimeslotUTC = timeslotUtc,
                CreateTimestampUTC = timeslotUtc,
                IsCheckedIn = isCheckedIn,
                IsCanceled = isCanceled
            };

            await context.Appointments.AddAsync(appt);
            await context.SaveChangesAsync();
            return appt;
        }
    }
}
