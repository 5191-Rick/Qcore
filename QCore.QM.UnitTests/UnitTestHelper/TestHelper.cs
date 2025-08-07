using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using Microsoft.Extensions.Logging;
using Moq;
using AutoMapper;
using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Helper;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class QueueTestHelper
    {
        // DB Context helper
        public static QCoreContext CreateInMemoryDbContext(string? dbName = "TestDb_Queue")
        {
            var options = new DbContextOptionsBuilder<QCoreContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new QCoreContext(options);
        }

        public static void SeedDefaultStatuses(QCoreContext context)
        {
            context.QueueStatuses.AddRange(
                new QueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", IsDeleted = false },
                new QueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", IsDeleted = false },
                new QueueStatus { Id = (int)QueueStatusEnum.Ended, Name = "Ended", IsDeleted = false },
                new QueueStatus { Id = (int)QueueStatusEnum.Missed, Name = "Missed", IsDeleted = false },
                new QueueStatus { Id = (int)QueueStatusEnum.Stored, Name = "Stored", IsDeleted = false },
                new QueueStatus { Id = (int)QueueStatusEnum.Transferred, Name = "Transferred", IsDeleted = false }
            );
            context.SaveChanges();
        }

        // Mock helpers
        public static Mock<IMapper> CreateMockMapper(QCoreContext context)
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<QCoreQueueDto>(It.IsAny<Queue>()))
                .Returns((Queue q) => new QCoreQueueDto
                {
                    QueueNumber = q.QueueNumber,
                    StatusId = q.StatusId,
                    StatusName = context.QueueStatuses.First(s => s.Id == q.StatusId).Name
                });

            return mockMapper;
        }

        public static Mock<ILogger<T>> CreateMockLogger<T>()
        {
            return new Mock<ILogger<T>>();
        }

        public static Mock<INodaClock> CreateMockClock(Instant fixedInstant)
        {
            var mockClock = new Mock<INodaClock>();
            mockClock.Setup(c => c.Now).Returns(fixedInstant);
            return mockClock;
        }
    }
}

