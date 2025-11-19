using Microsoft.EntityFrameworkCore;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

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
        public async Task GetAsync_ByGuid_WithValidGuid_ShouldReturnQueue()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();

            // Act
            var result = await _queueMgr.GetAsync(queue.Guid);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(queue.Id, result.Id);
            Assert.Equal(queue.QueueNumber, result.QueueNumber);
            Assert.Equal(queue.StatusId, result.StatusId);
        }

        [Fact]
        public async Task GetAsync_ByGuid_WithInvalidGuid_ShouldThrowArgumentException()
        {
            // Arrange
            var invalidGuid = Guid.NewGuid();

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _queueMgr.GetAsync(invalidGuid)
            );

            Assert.Contains("Unable to find queue", exception.Message);
        }

        [Fact]
        public async Task GetAsync_ById_WithValidId_ShouldReturnQueue()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();

            // Act
            var result = await _queueMgr.GetAsync(queue.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(queue.Id, result.Id);
            Assert.Equal(queue.QueueNumber, result.QueueNumber);
            Assert.Equal(queue.StatusId, result.StatusId);
        }

        [Fact]
        public async Task GetAsync_ById_WithInvalidId_ShouldThrowArgumentException()
        {
            // Arrange
            long invalidId = 99999;

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _queueMgr.GetAsync(invalidId)
            );

            Assert.Contains("Unable to find queue", exception.Message);
        }

        [Fact]
        public async Task EndQueueAsync_WithServingQueue_ShouldUpdateStatusToEndedAndSetEndTime()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            var originalServingTime = queue.ServingTimeUTC;

            // Act
            var result = await _queueMgr.EndQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Ended, result.StatusId);
            Assert.Equal(originalServingTime, result.ServingTimeUTC); // Should remain unchanged
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.EndTimeUTC);

            var endedQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Ended, endedQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.End);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task EndQueueAsync_WithWaitingQueue_ShouldSetServingTimeToEndTime()
        {
            // Arrange
            var queue = await BuildNewQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);    
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            Assert.Null(queue.ServingTimeUTC);

            // Act
            var result = await _queueMgr.EndQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Ended, result.StatusId);
            Assert.NotNull(result.ServingTimeUTC); 
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.ServingTimeUTC);
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.EndTimeUTC);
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

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.CallQueueAsync(queue, user, servicePoint)
            );

            // Assert
            Assert.Equal("Calling a completed queue is forbidden", exception.Message);
        }

        [Fact]
        public async Task CallQueueAsync_WithWaitingQueue_ShouldUpdateStatusToServing()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.CallQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Serving, result.StatusId);

            var servingQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Serving, servingQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueStatusTypeEnum.QueueIsServing);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task MissedQueueAsync_WithServingQueue_ShouldUpdateStatusToMissed()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.MissQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Missed, result.StatusId);
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.EndTimeUTC);

            var missedQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Missed, missedQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Miss);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task EndQueueAsync_WithCompleted_Queue_ShouldThrowInvalidOperationException()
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

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.EndQueueAsync(queue, user, servicePoint)
             );

            // Assert
            Assert.Equal("Ending a completed queue is forbidden", exception.Message);
        }

        [Fact]
        public async Task MissQueueAsync_WithCompleted_Queue_ShouldThrowInvalidOperationException()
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

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.MissQueueAsync(queue, user, servicePoint)
            );

            // Assert
            Assert.Equal("Missing a completed queue is forbidden", exception.Message);
        }


        [Fact]
        public async Task MissQueueAsync_WithValidQueue_ShouldUpdateStatusAndCreateQueueJourney()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.MissQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Missed, result.StatusId);
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.EndTimeUTC);

            var missedQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Missed, missedQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Miss);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task StoreQueueAsync_WithValidQueue_ShouldUpdateStatusAndCreateQueueJourney()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };

            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.StoreQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Stored, result.StatusId);
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.EndTimeUTC);

            var storedQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Stored, storedQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Store);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task ReactivateQueueAsync_WithNonStoredOrMissed_Queue_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var queue = new Queue
            {
                Status = new QueueStatus
                {
                    QueueStatusTypeId = (int)QueueStatusTypeEnum.QueueIsServing
                }
            };

            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1 };

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.ReactivateQueueAsync(queue, user, servicePoint)
            );

            // Assert
            Assert.Equal("Attempting to reactivea a queue that isn't stored", exception.Message);
        }

        [Fact]
        public async Task ReactivateQueueAsync_WithStoredQueue_ShouldSetStatusToWaitingAndResetTimes()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            queue.StatusId = (int)QueueStatusEnum.Stored;
            queue.EndTimeUTC = Instant.FromUtc(2025, 4, 24, 10, 0);

            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };
            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.ReactivateQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);
            Assert.NotNull(result.WaitingTimeUTC);
            Assert.Null(result.ServingTimeUTC);
            Assert.Null(result.EndTimeUTC);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Reactivate);
            Assert.NotNull(journey);
        }

        [Fact]
        public async Task ReactivateQueueAsync_WithMissedQueue_ShouldSetStatusToWaitingAndResetTimes()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            queue.StatusId = (int)QueueStatusEnum.Missed;
            queue.EndTimeUTC = Instant.FromUtc(2025, 4, 24, 10, 0);

            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1, Name = "Teller1" };
            await _context.Users.AddAsync(user);
            await _context.ServicePoints.AddAsync(servicePoint);
            await _context.SaveChangesAsync();

            // Act
            var result = await _queueMgr.ReactivateQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);
            Assert.NotNull(result.WaitingTimeUTC);
            Assert.Null(result.ServingTimeUTC);
            Assert.Null(result.EndTimeUTC);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Reactivate);
            Assert.NotNull(journey);
        }

        [Fact]
        public async Task TransferQueueAsync_WithSameService_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var queue = new Queue
            {
                ServiceId = 1,
                Service = new Service { Id = 1, Name = "Enquiry" }
            };

            var toService = new Service { Id = 1, Name = "Enquiry" };
            var user = new User { Id = 1 };
            var servicePoint = new ServicePoint { Id = 1 };

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.TransferQueueAsync(queue, toService, user, servicePoint)
            );

            // Assert
            Assert.Equal("Attempting to transfer to a service that queue is already in", exception.Message);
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