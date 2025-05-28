using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Implementation;
using Microsoft.Extensions.Logging;
using Moq;
using AutoMapper;
using NodaTime;
using QCore.QM.DAL.Interface;
using QCore.QM.Helper;

namespace QCore.UnitTest.UnitTestHelpers
{
    public static class QueueTestHelper
    {
        // DB Context helper
        public static QCoreContextBase CreateInMemoryDbContext(string? dbName = "TestDb_Queue")
        {
            var options = new DbContextOptionsBuilder<QCoreContextBase>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new QCoreContextBase(options);
        }

        public static void SeedDefaultStatuses(QCoreContextBase context)
        {
            context.QCoreQueueStatuses.AddRange(
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Waiting, Name = "Waiting", IsDeleted = false },
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Serving, Name = "Serving", IsDeleted = false },
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Ended, Name = "Ended", IsDeleted = false },
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Missed, Name = "Missed", IsDeleted = false },
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Stored, Name = "Stored", IsDeleted = false },
                new QCoreQueueStatus { Id = (int)QueueStatusEnum.Transferred, Name = "Transferred", IsDeleted = false }
            );
            context.SaveChanges();
        }

        // Mock helpers
        public static Mock<IMapper> CreateMockMapper(QCoreContextBase context)
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<QCoreQueueDto>(It.IsAny<QCoreQueue>()))
                .Returns((QCoreQueue q) => new QCoreQueueDto
                {
                    QueueNumber = q.QueueNumber,
                    StatusId = q.StatusId,
                    StatusName = context.QCoreQueueStatuses.First(s => s.Id == q.StatusId).Name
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

