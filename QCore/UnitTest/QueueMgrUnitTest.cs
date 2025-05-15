using Xunit;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using NodaTime;
using System.Threading.Tasks;
using QCore.UnitTest.UnitTestHelpers;
using QCore.QM.DTO;
using QCore.QM.Helper;
using System;
using Xunit.Abstractions;
using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace QCore.Tests
{
    public class QueueMgrTests : IDisposable
    {
        private readonly QCoreContextBase _context;
        private readonly QCoreQueueMgr _queueMgr;
        private readonly string _expectedQueueNumber;
        private readonly ITestOutputHelper _output;

        public QueueMgrTests()
        {

            // Setup
            _context = QueueTestHelper.CreateInMemoryDbContext();
            QueueTestHelper.SeedDefaultStatuses(_context);

            var fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);
            var mapper = QueueTestHelper.CreateMockMapper(_context).Object;
            var logger = QueueTestHelper.CreateMockLogger().Object;
            var clock = QueueTestHelper.CreateMockClock(fixedInstant).Object;

            _queueMgr = new QCoreQueueMgr(_context, logger, mapper, clock);

            _expectedQueueNumber = $"Q{fixedInstant.ToDateTimeUtc():yyyyMMddHHmmss}";
        }

        private QueueMgrTests(ITestOutputHelper output)
        {
            _output = output;
        }


        private QCoreQueue BuildNewQueue()
        {
            return new QCoreQueue
            {
                Id = 1,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Waiting,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                ServingTimeUTC = null,
                EndTimeUTC = null,
                PrevQueueId = null
            };
        }


        private QCoreQueue BuildNewServingQueue()
        {
            return new QCoreQueue
            {
                Id = 1,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Serving,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                ServingTimeUTC = Instant.FromUtc(2025, 4, 24, 13, 0),
                EndTimeUTC = null,
                PrevQueueId = null
            };
        }

        [Fact]
        public void ChangeQueueStatus_WaitingStatus_ThrowsInvalidOperationException()
        {
            // Arrange
            var queue = BuildNewQueue();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Waiting));
        }

        [Fact]
        public void ChangeQueueStatus_ServingStatus_SetsServingState()
        {
            // Arrange
            var queue = BuildNewQueue();

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Serving);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Serving, queue.StatusId);
        }

        [Fact]
        public void ChangeQueueStatus_ServingStatus_SetsServingTime()
        {

            // Arrange
            var queue = BuildNewQueue();

            Assert.Null(queue.ServingTimeUTC);

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Serving);

            // Assert
            Assert.NotNull(queue.ServingTimeUTC);
        }

        [Fact]
        public void ChangeQueueStatus_CompletedFromServing_ServingTimeUnchanged()
        {
            // Arrange
            var queue = BuildNewServingQueue();
            var servingTime = queue.ServingTimeUTC;

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Completed);

            // Assert
            Assert.Equal(servingTime, queue.ServingTimeUTC);
        }

        [Fact]
        public void ChangeQueueStatus_CompletedFromServing_StatusSet()
        {
            // Arrange
            var queue = BuildNewServingQueue();

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Completed);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Completed, queue.StatusId);
        }

        [Fact]
        public void ChangeQueueStatus_CompletedFromServing_EndTimeSet()
        {
            // Arrange
            var queue = BuildNewServingQueue();

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Completed);

            // Assert
            Assert.NotNull(queue.EndTimeUTC);
        }

        [Fact]
        public void ChangeQueueStatus_CompletedFromWaiting_EndTimeSet()
        {
            // Arrange
            var queue = BuildNewQueue();

            // Act
            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Completed);

            // Assert
            Assert.NotNull(queue.EndTimeUTC);
        }

        [Fact]
        public async Task AddQueue_ShouldAddQueueWithDefaultStatus()
        {
            // Act
            var result = await _queueMgr.AddQueue();
            Console.WriteLine("This is the " + result.QueueNumber);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Waiting", result.StatusName);
            Assert.Equal(1, result.StatusId);
            Assert.StartsWith("Q", result.QueueNumber);
            Assert.Equal(_expectedQueueNumber, result.QueueNumber);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
