using Microsoft.EntityFrameworkCore;
using NodaTime;
using QCore.QM.Common.Exceptions;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class AppointmentMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly AppointmentTestHelper.AppointmentStack _stack;
        private readonly Instant _now = AppointmentTestHelper.DefaultInstant;

        public AppointmentMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            _stack = AppointmentTestHelper.CreateAppointmentStack(_context);
        }

        [Fact]
        public async Task GetAsync_ByGuid_ReturnsAppointment()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            var result = await _stack.AppointmentMgr.GetAsync(appt.Guid);

            Assert.Equal(appt.Id, result.Id);
            Assert.NotNull(result.Service);
        }

        [Fact]
        public async Task GetAsync_InvalidGuid_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _stack.AppointmentMgr.GetAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task CanCheckinAsync_WithinWindow_ReturnsTrue()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            var result = await _stack.AppointmentMgr.CanCheckinAsync(appt);

            Assert.True(result);
        }

        [Fact]
        public async Task CanCheckinAsync_AlreadyCheckedIn_ReturnsFalse()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now, isCheckedIn: true);

            var result = await _stack.AppointmentMgr.CanCheckinAsync(appt);

            Assert.False(result);
        }

        [Fact]
        public async Task CanBeCanceledAsync_FutureDate_ReturnsTrue()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now.Plus(Duration.FromDays(1)));

            var result = await _stack.AppointmentMgr.CanBeCanceledAsync(appt);

            Assert.True(result);
        }

        [Fact]
        public async Task CanBeCanceledAsync_SameDay_ReturnsFalse()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            var result = await _stack.AppointmentMgr.CanBeCanceledAsync(appt);

            Assert.False(result);
        }

        [Fact]
        public async Task IsLateForAppointmentAsync_PastLateThreshold_ReturnsTrue()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            // Late threshold is 60 mins in the seeded global setting; timeslot 61 mins in the past.
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now.Minus(Duration.FromMinutes(61)));

            var result = await _stack.AppointmentMgr.IsLateForAppointmentAsync(appt);

            Assert.True(result);
        }

        [Fact]
        public async Task IsLateForAppointmentAsync_WithinWindow_ReturnsFalse()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            var result = await _stack.AppointmentMgr.IsLateForAppointmentAsync(appt);

            Assert.False(result);
        }

        [Fact]
        public async Task CheckinAsync_ValidWindow_CreatesQueueAndMarksCheckedIn()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            var queue = await _stack.AppointmentMgr.CheckinAsync(appt.Guid);

            Assert.NotNull(queue);
            Assert.Equal("AP0001", queue.QueueNumber);

            var fromDb = await _context.Appointments.AsNoTracking()
                .SingleAsync(a => a.Id == appt.Id);
            Assert.True(fromDb.IsCheckedIn);
        }

        [Fact]
        public async Task CheckinAsync_TooEarly_ThrowsTooEarlyException()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            // Early threshold is 30 mins; timeslot 31 mins in the future is still too early.
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now.Plus(Duration.FromMinutes(31)));

            await Assert.ThrowsAsync<AppointmentCheckInTooEarlyException>(
                () => _stack.AppointmentMgr.CheckinAsync(appt.Guid));
        }

        [Fact]
        public async Task CheckinAsync_AlreadyCheckedIn_ThrowsAlreadyCheckedInException()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now, isCheckedIn: true);

            await Assert.ThrowsAsync<AppointmentAlreadyCheckedInException>(
                () => _stack.AppointmentMgr.CheckinAsync(appt.Guid));
        }

        [Fact]
        public async Task CheckinAsync_Canceled_ThrowsCanceledException()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now, isCanceled: true);

            await Assert.ThrowsAsync<AppointmentCheckInWhenCanceledException>(
                () => _stack.AppointmentMgr.CheckinAsync(appt.Guid));
        }

        [Fact]
        public async Task CancelAppointmentAsync_FutureDate_MarksCanceled()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now.Plus(Duration.FromDays(1)));

            var result = await _stack.AppointmentMgr.CancelAppointmentAsync(appt.Guid);

            Assert.True(result.IsCanceled);
            var fromDb = await _context.Appointments.AsNoTracking()
                .SingleAsync(a => a.Id == appt.Id);
            Assert.True(fromDb.IsCanceled);
        }

        [Fact]
        public async Task CancelAppointmentAsync_SameDay_ThrowsInvalidOperationException()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var appt = await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _stack.AppointmentMgr.CancelAppointmentAsync(appt.Guid));
        }

        [Fact]
        public async Task GetActiveListAsync_FiltersByContactAndExcludesCanceled()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now, contact: "91110000");
            await AppointmentTestHelper.SeedAppointmentAsync(_context, service, _now, contact: "82220000");
            await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, _now, contact: "91110000", isCanceled: true);

            var all = await _stack.AppointmentMgr.GetActiveListAsync(null);
            var filtered = await _stack.AppointmentMgr.GetActiveListAsync("9111");

            Assert.Equal(2, all.Count);
            Assert.Single(filtered);
            Assert.Equal("91110000", filtered[0].ClientContact);
        }

        [Fact]
        public async Task CreateNewReservation_ValidTimeslot_CreatesPendingReservation()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            // Tomorrow (Thu) 08:30 SG matches the seeded global start time and is a valid open day.
            var timeslot = new DateTime(2025, 4, 24, 8, 30, 0);

            var reservation = await _stack.AppointmentMgr.CreateNewReservation(
                service, timeslot, "91234567");

            Assert.True(reservation.Id > 0);
            Assert.False(reservation.IsConfirmed);
            Assert.False(reservation.IsCanceled);
            Assert.Equal("91234567", reservation.ClientContact);
        }

        [Fact]
        public async Task GetReservationAsync_InvalidGuid_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _stack.AppointmentMgr.GetReservationAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task ConfirmReservationAndSaveAsync_CreateType_PersistsAppointment()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var timeslot = new DateTime(2025, 4, 24, 8, 30, 0);
            var reservation = await _stack.AppointmentMgr.CreateNewReservation(
                service, timeslot, "98887777");

            var appt = await _stack.AppointmentMgr.ConfirmReservationAndSaveAsync(reservation);

            Assert.True(appt.Id > 0);
            Assert.Equal("98887777", appt.ClientContact);

            var storedReservation = await _context.AppointmentReservations.AsNoTracking()
                .SingleAsync(r => r.Id == reservation.Id);
            Assert.True(storedReservation.IsConfirmed);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
