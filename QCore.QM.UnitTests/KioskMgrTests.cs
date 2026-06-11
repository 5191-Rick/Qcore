using Microsoft.EntityFrameworkCore;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DAL.Implementation;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class KioskMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreKioskMgr _kioskMgr;
        private readonly ServicesTestHelper.QueueStack _stack;

        public KioskMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            _stack = ServicesTestHelper.CreateQueueStack(_context);
            _kioskMgr = new QCoreKioskMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreKioskMgr>().Object,
                _stack.ServiceMgr,
                _stack.QueueMgr);
        }

        [Fact]
        public async Task CreateAsync_WithMappedService_PersistsKiosk()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("KioskSvc", "K"));

            var result = await _kioskMgr.CreateAsync(new QCoreKioskCreateDto
            {
                Name = "Lobby Kiosk",
                Code = "LOBBY01",
                MappedServicesGuidList = new List<Guid> { service.Guid },
                IsEKiosk = false,
                ShouldVerifyViaIpAddress = false
            });

            Assert.True(result.Id > 0);
            Assert.Equal("Lobby Kiosk", result.Name);
            Assert.Single(result.Services);
        }

        [Fact]
        public async Task CreateAsync_WithDuplicateName_ThrowsArgumentException()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("S1", "S1"));
            await _kioskMgr.CreateAsync(new QCoreKioskCreateDto
            {
                Name = "SameName",
                MappedServicesGuidList = new List<Guid> { service.Guid }
            });

            await Assert.ThrowsAsync<ArgumentException>(() => _kioskMgr.CreateAsync(
                new QCoreKioskCreateDto
                {
                    Name = "SameName",
                    MappedServicesGuidList = new List<Guid> { service.Guid }
                }));
        }

        [Fact]
        public async Task GetKioskViaCode_ReturnsKiosk()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("CodeSvc", "C"));
            await ServicesTestHelper.SeedKioskWithServiceAsync(_context, service, "FINDME");

            var result = await _kioskMgr.GetKioskViaCode("FINDME");

            Assert.Equal("FINDME", result.Code);
        }

        [Fact]
        public async Task GetEKioskViaCode_NonEKiosk_ThrowsArgumentException()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("E1", "E"));
            await ServicesTestHelper.SeedKioskWithServiceAsync(_context, service, "NOTEK", isEKiosk: false);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _kioskMgr.GetEKioskViaCode("NOTEK"));
        }

        [Fact]
        public async Task CreateQueueAsync_WithMappedService_CreatesQueue()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("Ticket", "T"));
            var kiosk = await ServicesTestHelper.SeedKioskWithServiceAsync(_context, service, "QK001");

            var result = await _kioskMgr.CreateQueueAsync(kiosk.Guid, service.Guid, "");

            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Waiting, result!.StatusId);
            Assert.StartsWith("T", result.QueueNumber);
        }

        [Fact]
        public async Task CreateQueueAsync_UnmappedService_ThrowsArgumentException()
        {
            var mapped = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("Mapped", "M"));
            var other = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("Other", "O"));
            var kiosk = await ServicesTestHelper.SeedKioskWithServiceAsync(_context, mapped, "UNMAP");

            await Assert.ThrowsAsync<ArgumentException>(
                () => _kioskMgr.CreateQueueAsync(kiosk.Guid, other.Guid, ""));
        }

        [Fact]
        public async Task GetSecretKeyByCodeAsync_ReturnsParsedGuid()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("Sec", "S"));
            var secret = Guid.NewGuid();
            var kiosk = await ServicesTestHelper.SeedKioskWithServiceAsync(_context, service, "SECRET");
            kiosk.SecretKey = secret.ToString();
            await _context.SaveChangesAsync();

            var result = await _kioskMgr.GetSecretKeyByCodeAsync("SECRET");

            Assert.Equal(secret, result);
        }

        [Fact]
        public async Task DeleteAsync_SoftDeletesKiosk()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto());
            var kiosk = await ServicesTestHelper.SeedKioskWithServiceAsync(_context, service, "DEL");

            var result = await _kioskMgr.DeleteAsync(kiosk.Guid);

            Assert.True(result);
            var fromDb = await _context.Kiosks.AsNoTracking()
                .SingleAsync(k => k.Id == kiosk.Id);
            Assert.True(fromDb.IsDeleted);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
