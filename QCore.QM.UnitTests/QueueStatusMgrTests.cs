using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class QueueStatusMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreQueueStatusMgr _queueStatusMgr;

        public QueueStatusMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            QueueTestHelper.SeedDefaultStatuses(_context);

            var logger = QueueTestHelper.CreateMockLogger<QCoreQueueStatusMgr>().Object;
            _queueStatusMgr = new QCoreQueueStatusMgr(_context, logger);
        }

        [Fact]
        public async Task GetListAsync_ReturnsSeededStatuses()
        {
            var result = await _queueStatusMgr.GetListAsync();

            Assert.Equal(5, result.Count);
            Assert.Contains(result, s => s.Id == (int)QueueStatusEnum.Waiting);
            Assert.Contains(result, s => s.Id == (int)QueueStatusEnum.Serving);
        }

        [Fact]
        public async Task GetAsync_ByEnum_WithValidStatus_ReturnsStatus()
        {
            var result = await _queueStatusMgr.GetAsync(QueueStatusEnum.Waiting);

            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Waiting, result.Id);
            Assert.Equal("Waiting", result.Name);
            Assert.Equal((int)QueueStatusTypeEnum.QueueIsWaiting, result.QueueStatusTypeId);
        }

        [Fact]
        public async Task GetAsync_ById_WithValidId_ReturnsStatus()
        {
            var result = await _queueStatusMgr.GetAsync((int)QueueStatusEnum.Serving);

            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Serving, result.Id);
            Assert.Equal("Serving", result.Name);
        }

        [Fact]
        public async Task GetAsync_ById_WithInvalidId_ThrowsArgumentException()
        {
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _queueStatusMgr.GetAsync(99999));

            Assert.Contains("Unable to find queue", exception.Message);
        }

        [Fact]
        public async Task GetAsync_ByEnum_WithDeletedStatus_ThrowsArgumentException()
        {
            var deleted = new QueueStatus
            {
                Id = 99,
                Name = "Deleted",
                IsDeleted = true,
                QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsWaiting
            };
            await _context.QueueStatuses.AddAsync(deleted);
            await _context.SaveChangesAsync();

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _queueStatusMgr.GetAsync(99));

            Assert.Contains("deleted queueStatus", exception.Message);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
