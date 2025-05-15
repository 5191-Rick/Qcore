using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Implementation;
using Microsoft.Extensions.Logging;
using Moq;
using AutoMapper;
using NodaTime;
using QCore.QM.DAL.Interface;

namespace QCore.UnitTest.UnitTestHelpers
{
    public static class QueueTestHelper
    {
        // DB Context helper
        public static QCoreContextBase CreateInMemoryDbContext(string? dbName = null)
        {
            var options = new DbContextOptionsBuilder<QCoreContextBase>()
                .UseInMemoryDatabase(databaseName: "TestDb_Queue")
                .Options;

            return new QCoreContextBase(options);
        }

        public static void SeedDefaultStatuses(QCoreContextBase context)
        {
            context.QCoreQueueStatuses.Add(new QCoreQueueStatus
            {
            
                Name = "Waiting",
             
            });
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

        public static Mock<ILogger<QCoreQueueMgr>> CreateMockLogger()
        {
            return new Mock<ILogger<QCoreQueueMgr>>();
        }

        public static Mock<INodaClock> CreateMockClock(Instant fixedInstant)
        {
            var mockClock = new Mock<INodaClock>();
            mockClock.Setup(c => c.Now).Returns(fixedInstant);
            return mockClock;
        }
    }
}

