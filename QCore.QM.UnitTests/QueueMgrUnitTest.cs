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
            _queueMgr = new QCoreQueueMgr(_context, _queueStatusMgr, queueLogger, clock);

        }

        private async Task<(User User, ServicePoint ServicePoint)> SeedActorAsync()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);
            var servicePoint = await QueueTestHelper.SeedServicePointAsync(_context);
            return (user, servicePoint);
        }

        private async Task<Queue> BuildNewQueueAsync()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var queue = new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Waiting,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                WaitingTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                Remarks = "",
                ServingTimeUTC = null,
                EndTimeUTC = null,
            };

            var entity = await _context.AddAsync(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }


        private async Task<Queue> BuildNewServingQueueAsync()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var queue = new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "Q20250424110000",
                StatusId = (int)QueueStatusEnum.Serving,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                WaitingTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                ServingTimeUTC = Instant.FromUtc(2025, 4, 24, 13, 0),
                Remarks = "",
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
            var (user, servicePoint) = await SeedActorAsync();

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
            var (user, servicePoint) = await SeedActorAsync();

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
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var endedStatus = await _context.QueueStatuses
                .Include(s => s.QueueStatusType)
                .FirstAsync(s => s.Id == (int)QueueStatusEnum.Ended);

            var queue = new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "ENDED001",
                StatusId = (int)QueueStatusEnum.Ended,
                CreateTimeUTC = Instant.FromUtc(2025, 4, 24, 11, 0),
                Remarks = "",
                Status = endedStatus
            };
            await _context.Queues.AddAsync(queue);
            await _context.SaveChangesAsync();

            var user = await QueueTestHelper.SeedUserAsync(_context);
            var servicePoint = await QueueTestHelper.SeedServicePointAsync(_context);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.CallQueueAsync(queue, user, servicePoint)
            );

            Assert.Equal("Calling a completed queue is forbidden", exception.Message);
        }

        [Fact]
        public async Task CallQueueAsync_WithWaitingQueue_ShouldUpdateStatusToServing()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var (user, servicePoint) = await SeedActorAsync();

            // Act
            var result = await _queueMgr.CallQueueAsync(queue, user, servicePoint);

            // Assert
            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Serving, result.StatusId);

            var servingQueue = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal((int)QueueStatusEnum.Serving, servingQueue?.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j => j.QueueId == queue.Id && j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Call);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task MissedQueueAsync_WithServingQueue_ShouldUpdateStatusToMissed()
        {
            // Arrange
            var queue = await BuildNewServingQueueAsync();
            var (user, servicePoint) = await SeedActorAsync();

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

            var (user, servicePoint) = await SeedActorAsync();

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

            var (user, servicePoint) = await SeedActorAsync();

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
            var (user, servicePoint) = await SeedActorAsync();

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
            var (user, servicePoint) = await SeedActorAsync();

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

            var (user, servicePoint) = await SeedActorAsync();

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

            var (user, servicePoint) = await SeedActorAsync();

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

            var (user, servicePoint) = await SeedActorAsync();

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
            var (user, servicePoint) = await SeedActorAsync();

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _queueMgr.TransferQueueAsync(queue, toService, user, servicePoint)
            );

            // Assert
            Assert.Equal("Attempting to transfer to a service that queue is already in", exception.Message);
        }

        [Fact]
        public async Task GetListAsync_ReturnsAllQueues()
        {
            await BuildNewQueueAsync();

            var result = await _queueMgr.GetListAsync();

            Assert.Single(result);
        }

        [Fact]
        public async Task CreateQueueViaServicePointAsync_CreatesQueueAndJourney()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var servicePoint = await QueueTestHelper.SeedServicePointAsync(_context);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _queueMgr.CreateQueueViaServicePointAsync(
                service, "A001", "walk-in", user, servicePoint);

            Assert.True(result.Id > 0);
            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);
            Assert.Equal(service.Id, result.ServiceId);
            Assert.Equal("A001", result.QueueNumber);
            Assert.Equal(Instant.FromUtc(2025, 4, 24, 11, 0), result.CreateTimeUTC);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j =>
                    j.QueueId == result.Id &&
                    j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Create);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
            Assert.Equal(servicePoint.Id, journey.ServicePointId);
        }

        [Fact]
        public async Task CreateQueueViaKioskAsync_CreatesQueueAndJourney()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var kiosk = await QueueTestHelper.SeedKioskAsync(_context);

            var result = await _queueMgr.CreateQueueViaKioskAsync(service, "A002", "", kiosk);

            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j =>
                    j.QueueId == result.Id &&
                    j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Create);

            Assert.NotNull(journey);
            Assert.Equal(kiosk.Id, journey.KioskId);
        }

        [Fact]
        public async Task CreateQueueViaGreeterAsync_CreatesQueueAndJourney()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _queueMgr.CreateQueueViaGreeterAsync(service, "A003", "greeter", user);

            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j =>
                    j.QueueId == result.Id &&
                    j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Create);

            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
        }

        [Fact]
        public async Task CreateQueueViaAppointmentCheckinAsync_CreatesQueueLinkedToAppointment()
        {
            var fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var appt = new Appointment
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                Service = service,
                ClientContact = "91234567",
                TimeslotUTC = fixedInstant,
                CreateTimestampUTC = fixedInstant
            };
            await _context.Appointments.AddAsync(appt);
            await _context.SaveChangesAsync();

            var result = await _queueMgr.CreateQueueViaAppointmentCheckinAsync(appt, "A004", "appt");

            Assert.Equal(appt.Id, result.AppointmentId);
            Assert.Equal((int)QueueStatusEnum.Waiting, result.StatusId);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j =>
                    j.QueueId == result.Id &&
                    j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Create);

            Assert.NotNull(journey);
        }

        [Fact]
        public async Task EditQueueRemarksAsync_UpdatesRemarks()
        {
            var queue = await BuildNewQueueAsync();
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _queueMgr.EditQueueRemarksAsync(queue, "updated remarks", user);

            Assert.Equal("updated remarks", result.Remarks);

            var fromDb = await _context.Queues.FindAsync(queue.Id);
            Assert.Equal("updated remarks", fromDb?.Remarks);
        }

        [Fact]
        public async Task GetQueuePositionAsync_WhenWaiting_ReturnsPositivePosition()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, queuePrefix: "POS");
            var earlier = Instant.FromUtc(2025, 4, 24, 10, 0);
            var later = Instant.FromUtc(2025, 4, 24, 11, 30);

            await _context.Queues.AddRangeAsync(
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "POS001",
                    StatusId = (int)QueueStatusEnum.Waiting,
                    CreateTimeUTC = earlier,
                    WaitingTimeUTC = earlier,
                    Remarks = ""
                },
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "POS002",
                    StatusId = (int)QueueStatusEnum.Waiting,
                    CreateTimeUTC = later,
                    WaitingTimeUTC = later,
                    Remarks = ""
                });
            await _context.SaveChangesAsync();

            var laterQueue = await _queueMgr.GetAsync(
                (await _context.Queues.SingleAsync(q => q.QueueNumber == "POS002")).Guid);

            var position = await _queueMgr.GetQueuePositionAsync(laterQueue);
            Assert.True(position > 1);
        }

        [Fact]
        public async Task GetQueuePositionAsync_WhenNotWaiting_ReturnsZero()
        {
            var queue = await BuildNewServingQueueAsync();
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            queue.Service = service;

            var position = await _queueMgr.GetQueuePositionAsync(queue);

            Assert.Equal(0, position);
        }

        [Fact]
        public async Task SearchActiveQueues_WithFilter_ReturnsMatchingQueues()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);

            await _context.Queues.AddRangeAsync(
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "MATCH001",
                    StatusId = (int)QueueStatusEnum.Waiting,
                    CreateTimeUTC = fixedInstant,
                    WaitingTimeUTC = fixedInstant,
                    Remarks = "",
                    IsArchived = false
                },
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "OTHER999",
                    StatusId = (int)QueueStatusEnum.Waiting,
                    CreateTimeUTC = fixedInstant,
                    WaitingTimeUTC = fixedInstant,
                    Remarks = "",
                    IsArchived = false
                });
            await _context.SaveChangesAsync();

            var result = await _queueMgr.SearchActiveQueues("MATCH");

            Assert.Single(result);
            Assert.Equal("MATCH001", result[0].QueueNumber);
        }

        [Fact]
        public async Task SearchActiveQueues_ExcludesArchivedQueues()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var fixedInstant = Instant.FromUtc(2025, 4, 24, 11, 0);

            await _context.Queues.AddRangeAsync(
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "ACTIVE001",
                    StatusId = (int)QueueStatusEnum.Waiting,
                    CreateTimeUTC = fixedInstant,
                    WaitingTimeUTC = fixedInstant,
                    Remarks = "",
                    IsArchived = false
                },
                new Queue
                {
                    Guid = Guid.NewGuid(),
                    ServiceId = service.Id,
                    QueueNumber = "ARCHIVED001",
                    StatusId = (int)QueueStatusEnum.Ended,
                    CreateTimeUTC = fixedInstant,
                    Remarks = "",
                    IsArchived = true
                });
            await _context.SaveChangesAsync();

            var result = await _queueMgr.SearchActiveQueues("");

            Assert.Single(result);
            Assert.Equal("ACTIVE001", result[0].QueueNumber);
        }

        [Fact]
        public async Task ArchiveQueuesAsync_ArchivesQueuesFromPreviousDay()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var yesterday = Instant.FromUtc(2025, 4, 23, 3, 0);
            var today = Instant.FromUtc(2025, 4, 24, 3, 0);

            await _context.Queues.AddAsync(new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "OLD001",
                StatusId = (int)QueueStatusEnum.Ended,
                CreateTimeUTC = yesterday,
                Remarks = "",
                IsArchived = false
            });
            await _context.Queues.AddAsync(new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "TODAY001",
                StatusId = (int)QueueStatusEnum.Waiting,
                CreateTimeUTC = today,
                WaitingTimeUTC = today,
                Remarks = "",
                IsArchived = false
            });
            await _context.SaveChangesAsync();

            await _queueMgr.ArchiveQueuesAsync();

            var oldQueue = await _context.Queues.SingleAsync(q => q.QueueNumber == "OLD001");
            var todayQueue = await _context.Queues.SingleAsync(q => q.QueueNumber == "TODAY001");

            Assert.True(oldQueue.IsArchived);
            Assert.NotNull(oldQueue.ArchivalTimeUTC);
            Assert.False(todayQueue.IsArchived);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}