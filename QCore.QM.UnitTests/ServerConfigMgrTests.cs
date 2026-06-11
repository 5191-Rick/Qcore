using Microsoft.EntityFrameworkCore;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DAL.Implementation;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ServerConfigMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreServerConfigMgr _serverConfigMgr;

        public ServerConfigMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            _serverConfigMgr = new QCoreServerConfigMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreServerConfigMgr>().Object);
        }

        [Fact]
        public async Task GetListAsync_ReturnsSeededConfigs()
        {
            var result = await _serverConfigMgr.GetListAsync();

            Assert.True(result.Count >= 2);
            Assert.Contains(result, c => c.Id == (int)ServerConfigEnum.ArchivingTime);
        }

        [Fact]
        public async Task GetAsync_ByEnum_ReturnsArchivingTime()
        {
            var result = await _serverConfigMgr.GetAsync(ServerConfigEnum.ArchivingTime);

            Assert.Equal((int)ServerConfigEnum.ArchivingTime, result.Id);
            Assert.Equal("00:05", result.Value);
        }

        [Fact]
        public async Task GetAsync_ByInvalidId_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _serverConfigMgr.GetAsync(99999));
        }

        [Fact]
        public async Task GetArchivingTimeAsync_ParsesSeededValue()
        {
            var time = await _serverConfigMgr.GetArchivingTimeAsync();

            Assert.Equal(new TimeOnly(0, 5), time);
        }

        [Fact]
        public async Task GetCleanupQueuesAndServicesTime_ParsesSeededValue()
        {
            var time = await _serverConfigMgr.GetCleanupQueuesAndServicesTime();

            Assert.Equal(new TimeOnly(23, 55), time);
        }

        [Fact]
        public async Task EditAsync_UpdatesConfigValue()
        {
            var config = await _serverConfigMgr.GetAsync(ServerConfigEnum.ArchivingTime);
            config.Value = "01:30";

            var result = await _serverConfigMgr.EditAsync(config);

            Assert.Equal("01:30", result.Value);
            var fromDb = await _context.ServerConfigs.FindAsync(config.Id);
            Assert.Equal("01:30", fromDb?.Value);
        }

        [Fact]
        public async Task EditAsync_WithEmptyName_ThrowsArgumentException()
        {
            var config = await _serverConfigMgr.GetAsync(ServerConfigEnum.ArchivingTime);
            config.Name = "   ";

            await Assert.ThrowsAsync<ArgumentException>(
                () => _serverConfigMgr.EditAsync(config));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
