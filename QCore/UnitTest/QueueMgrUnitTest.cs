using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Implementation;
using QCore.QM.Helper;
using Moq;
using AutoMapper;
using QCore.QM.DAL.Interface;
using Microsoft.Extensions.Logging;
using NUnit.Framework.Legacy;

namespace QCore.Tests
{
    public class QueueMgrTests
    {
        private QcoreContext? _context;
        private QueueMgr? _queueMgr;


        //[TearDown]
        //public void CleanUp()
        //{
        //    _context.Database.EnsureDeleted();
        //    _context.Dispose();
        //}

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<QcoreContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_Queue")
                .Options;

            

            // Initialize the context with the in-memory database
            _context = new QcoreContext(options);
            Console.WriteLine("Queues in DB: " + _context.Queues.Count());

            // Dynamically add status data to simulate the "Waiting" status
            _context.QueueStatuses.Add(new QueueStatus { Id = 1, Name = "Waiting", Description = "Customer is waiting" });
             _context.SaveChanges();

            Console.WriteLine("Current data in DB");
            foreach (var status in _context.QueueStatuses.ToList())
            {
                Console.WriteLine($"Id: {status.Id}, Name: {status.Name}, Description: {status.Description}");
            }

            //Uses mockImapper to highlight this is just to do unit test, not intergration test
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<QueueDto>(It.IsAny<Queue>()))
                .Returns((Queue q) => new QueueDto
                {
                    QueueNumber = q.QueueNumber,
                    StatusId = q.StatusId,
                    StatusName = _context.QueueStatuses.FirstOrDefault(s => s.Id == q.StatusId)?.Name!
                });

            //Initialize QueueMgr with the in-memory context _context is passing all the data saved above to _queueMgr
            _queueMgr = new QueueMgr(_context,
                new Mock<ILogger<QueueMgr>>().
                Object, mockMapper.Object, 
                new Mock<INodaClock>().Object);
        }

        [Test]
        public async Task AddQueue_ShouldAddQueueWithDefaultStatus()
        {
          //Call AddQueue method to simulate adding a new queue
            var result = await _queueMgr!.AddQueue();

            ClassicAssert.NotNull(result);  
            ClassicAssert.AreEqual("Q", result.QueueNumber.Substring(0, 1)); 
            ClassicAssert.AreEqual("Waiting", result.StatusName);  
            ClassicAssert.AreEqual(1, result.StatusId);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
