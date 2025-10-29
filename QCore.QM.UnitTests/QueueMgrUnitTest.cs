using Xunit;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using NodaTime;
using QCore.QM.UnitTests.UnitTestHelper;
using QCore.QM.Common;

namespace QCore.QM.UnitTests
{
    public class QueueMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreQueueStatusMgr _queueStatusMgr;
        private readonly QCoreQueueMgr _queueMgr; 

        public QueueMgrTests()
        {
            // Setup
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            QueueTestHelper.SeedDefaultStatuses(_context);

            var fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);
            var mapper = QueueTestHelper.CreateMockMapper(_context).Object;
            var queueStatusLogger = QueueTestHelper.CreateMockLogger<QCoreQueueStatusMgr>().Object;
            var queueLogger = QueueTestHelper.CreateMockLogger<QCoreQueueMgr>().Object;
            var clock = QueueTestHelper.CreateMockClock(fixedInstant).Object;

            _queueStatusMgr = new QCoreQueueStatusMgr(_context, queueStatusLogger);
            _queueMgr = new QCoreQueueMgr(_context, _queueStatusMgr, queueLogger, mapper, clock);

        }


        private async Task<Queue> BuildNewQueueAsync()
        {
            Queue queue = new Queue
            {
                Id = 1,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Waiting,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                ServingTimeUTC = null,
                EndTimeUTC = null,
            };

            var entity = await _context.AddAsync(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }


        private async Task<Queue> BuildNewServingQueueAsync()
        {
            Queue queue = new Queue
            {
                Id = 2,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Serving,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                ServingTimeUTC = Instant.FromUtc(2025, 4, 24, 13, 0),
                EndTimeUTC = null,
            };

            var entity = await _context.AddAsync(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }


        [Fact]
        public async Task CallQueueAsync_WithCompletedQueue_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var queue = new Queue
            {
        
                Status = new QueueStatus
                {
                    
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsCompleted
                }
            };

            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1 };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.CallQueueAsync(queue, user, servicePoint)
            );

            Assert.Equal("Call a completed queue is forbidden", exception.Message);
        }

        /*
        [Fact]
        public async Task ChangeQueueStatus_WaitingStatus_ThrowsInvalidOperationException()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Waiting));
        }

        [Fact]
        public async Task ChangeQueueStatus_ServingStatus_SetsServingState()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Serving);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Serving, queue.StatusId);
        }

        [Fact]
        public async Task ChangeQueueStatus_ServingStatus_SetsServingTime()
        {

            // Arrange
            var queue = await BuildNewQueueAsync();

            Assert.Null(queue.ServingTimeUTC);

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Serving);

            // Assert
            Assert.NotNull(queue.ServingTimeUTC);
        }

        [Fact]
        public async Task ChangeQueueStatus_CompletedFromServing_ServingTimeUnchanged()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var servingTime = queue.ServingTimeUTC;

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Ended);

            // Assert
            Assert.Equal(servingTime, queue.ServingTimeUTC);
        }

        [Fact]
        public async Task ChangeQueueStatus_CompletedFromServing_StatusSet()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Ended);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Ended, queue.StatusId);
        }

        [Fact]
        public async Task ChangeQueueStatus_CompletedFromServing_EndTimeSet()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Ended);

            // Assert
            Assert.NotNull(queue.EndTimeUTC);
        }

        [Fact]
        public async Task ChangeQueueStatus_CompletedFromWaiting_EndTimeSet()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();

            // Act
            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Ended);

            // Assert
            Assert.NotNull(queue.EndTimeUTC);
        }
        */

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
