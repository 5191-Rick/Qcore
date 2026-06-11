using Microsoft.Extensions.Logging;
using Moq;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ReportMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreReportMgr _reportMgr;
        private readonly INodaClock _clock;

        public ReportMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            QueueTestHelper.SeedDefaultStatuses(_context);

            _clock = AppointmentTestHelper.CreateRealClock();

            _reportMgr = new QCoreReportMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreReportMgr>().Object,
                Mock.Of<IQCoreServiceMgr>(),
                Mock.Of<IQCoreServicePointMgr>(),
                _clock,
                Mock.Of<IQCoreUserMgr>());
        }

        [Fact]
        public async Task GetQueueAuditReportAsync_EmptyRange_ReturnsReportWithDates()
        {
            var start = new DateTime(2025, 4, 22);
            var end = new DateTime(2025, 4, 24);

            var report = await _reportMgr.GetQueueAuditReportAsync(start, end);

            Assert.NotNull(report);
            Assert.Equal(start, report.StartDate);
            Assert.Empty(report.List);
        }

        [Fact]
        public async Task GetQueueAuditReportAsync_StartAfterEnd_ThrowsArgumentException()
        {
            var start = new DateTime(2025, 4, 24);
            var end = new DateTime(2025, 4, 22);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _reportMgr.GetQueueAuditReportAsync(start, end));
        }

        [Fact]
        public async Task GetAppointmentReportAsync_ReturnsAppointmentsInRange()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, AppointmentTestHelper.DefaultInstant, contact: "91234567");

            var start = new DateTime(2025, 4, 22);
            var end = new DateTime(2025, 4, 24);

            var report = await _reportMgr.GetAppointmentReportAsync(
                start, end, new List<Guid>(), string.Empty);

            Assert.Single(report.List);
            Assert.Equal("91234567", report.List[0].Contact);
        }

        [Fact]
        public async Task GetAppointmentReportAsync_ContactFilter_ReturnsOnlyMatching()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, AppointmentTestHelper.DefaultInstant, contact: "91110000");
            await AppointmentTestHelper.SeedAppointmentAsync(
                _context, service, AppointmentTestHelper.DefaultInstant, contact: "82220000");

            var start = new DateTime(2025, 4, 22);
            var end = new DateTime(2025, 4, 24);

            var report = await _reportMgr.GetAppointmentReportAsync(
                start, end, new List<Guid>(), "9111");

            Assert.Single(report.List);
            Assert.Equal("91110000", report.List[0].Contact);
        }

        [Fact]
        public async Task GetAppointmentReportAsync_StartAfterEnd_ThrowsArgumentException()
        {
            var start = new DateTime(2025, 4, 24);
            var end = new DateTime(2025, 4, 22);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _reportMgr.GetAppointmentReportAsync(
                    start, end, new List<Guid>(), string.Empty));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
