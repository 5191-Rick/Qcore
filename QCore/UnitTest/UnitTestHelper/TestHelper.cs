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
        public static QcoreContext CreateInMemoryDbContext(string? dbName = null)
        {
            var options = new DbContextOptionsBuilder<QcoreContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_Queue")
                .Options;

            return new QcoreContext(options);
        }

        public static void SeedDefaultStatuses(QcoreContext context)
        {
            context.QueueStatuses.Add(new QueueStatus
            {
            
                Name = "Waiting",
             
            });
            context.SaveChanges();
        }

        // Mock helpers
        public static Mock<IMapper> CreateMockMapper(QcoreContext context)
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<QueueDto>(It.IsAny<Queue>()))
                .Returns((Queue q) => new QueueDto
                {
                    QueueNumber = q.QueueNumber,
                    StatusId = q.StatusId,
                    StatusName = context.QueueStatuses.First(s => s.Id == q.StatusId).Name
                });

            return mockMapper;
        }

        public static Mock<ILogger<QueueMgr>> CreateMockLogger()
        {
            return new Mock<ILogger<QueueMgr>>();
        }

        public static Mock<INodaClock> CreateMockClock(Instant fixedInstant)
        {
            var mockClock = new Mock<INodaClock>();
            mockClock.Setup(c => c.Now).Returns(fixedInstant);
            return mockClock;
        }
    }
}

