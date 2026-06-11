using Microsoft.EntityFrameworkCore;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ServiceMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreServiceMgr _serviceMgr;

        public ServiceMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            _serviceMgr = new QCoreServiceMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreServiceMgr>().Object);
        }

        [Fact]
        public async Task CreateAsync_WithValidDto_PersistsService()
        {
            var dto = Phase3TestHelper.ValidServiceCreateDto("Billing", "B");

            var result = await _serviceMgr.CreateAsync(dto);

            Assert.True(result.Id > 0);
            Assert.Equal("Billing", result.Name);
            Assert.Equal("B", result.QueuePrefix);
            Assert.False(result.IsDeleted);
        }

        [Fact]
        public async Task CreateAsync_WithDuplicateName_ThrowsArgumentException()
        {
            await _serviceMgr.CreateAsync(Phase3TestHelper.ValidServiceCreateDto("Duplicate", "D1"));
            var dto2 = Phase3TestHelper.ValidServiceCreateDto("Duplicate", "D2", "0001", "0099");

            await Assert.ThrowsAsync<ArgumentException>(
                () => _serviceMgr.CreateAsync(dto2));
        }

        [Fact]
        public async Task CreateAsync_WithInvalidRange_ThrowsArgumentException()
        {
            var dto = Phase3TestHelper.ValidServiceCreateDto("BadRange", "X", "0100", "0001");

            await Assert.ThrowsAsync<ArgumentException>(
                () => _serviceMgr.CreateAsync(dto));
        }

        [Fact]
        public async Task GetAsync_ByGuid_ReturnsService()
        {
            var created = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto());

            var result = await _serviceMgr.GetAsync(created.Guid);

            Assert.Equal(created.Id, result.Id);
        }

        [Fact]
        public async Task GetListAsync_ExcludesDeletedServices()
        {
            var active = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto("Active", "A1"));
            var toRemove = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto("Removed", "R1"));
            await _serviceMgr.DeleteAsync(toRemove.Guid);

            var result = await _serviceMgr.GetListAsync();

            Assert.Contains(result, s => s.Guid == active.Guid);
            Assert.DoesNotContain(result, s => s.Name == "Removed");
        }

        [Fact]
        public async Task GetAppointmentServiceListAsync_ReturnsOnlyAppointmentServices()
        {
            await _serviceMgr.CreateAsync(new QCoreServiceCreateDto
            {
                Name = "WalkIn",
                QueuePrefix = "W",
                QueueStartRange = "0001",
                QueueEndRange = "0099",
                AllowAppointments = false
            });
            await _serviceMgr.CreateAsync(new QCoreServiceCreateDto
            {
                Name = "ApptOnly",
                QueuePrefix = "P",
                QueueStartRange = "0001",
                QueueEndRange = "0099",
                AllowAppointments = true
            });

            var result = await _serviceMgr.GetAppointmentServiceListAsync();

            Assert.Single(result);
            Assert.Equal("ApptOnly", result[0].Name);
        }

        [Fact]
        public async Task GenerateNextQueueNumber_FirstCall_ReturnsPrefixedStart()
        {
            var service = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto("QueueGen", "Q", "0001", "0005"));

            var number = await _serviceMgr.GenerateNextQueueNumber(service);

            Assert.Equal("Q0001", number);
        }

        [Fact]
        public async Task GenerateNextQueueNumberAndSaveAsync_IncrementsStoredCounter()
        {
            var service = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto("Inc", "I", "0001", "0005"));

            var first = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);
            var second = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);

            Assert.Equal("I0001", first);
            Assert.Equal("I0002", second);
        }

        [Fact]
        public async Task DeleteAsync_SoftDeletesService()
        {
            var service = await _serviceMgr.CreateAsync(
                Phase3TestHelper.ValidServiceCreateDto());

            var result = await _serviceMgr.DeleteAsync(service.Guid);

            Assert.True(result);
            var fromDb = await _context.Services.AsNoTracking()
                .SingleAsync(s => s.Id == service.Id);
            Assert.True(fromDb.IsDeleted);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
