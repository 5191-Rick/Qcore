using Microsoft.EntityFrameworkCore;
using Moq;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class DisplayMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreDisplayMgr _displayMgr;

        public DisplayMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            _displayMgr = ServicesTestHelper.CreateDisplayMgr(_context);
        }

        [Fact]
        public async Task CreateAsync_WithServicePoint_PersistsDisplay()
        {
            var sp = await QueueTestHelper.SeedServicePointAsync(_context, "Counter1");

            var result = await _displayMgr.CreateAsync(new QCoreDisplayCreateDto
            {
                Name = "Main Display",
                Code = "DISP01",
                Marquee = "Welcome",
                MappedServicePointsGuidList = new List<Guid> { sp.Guid }
            });

            Assert.True(result.Id > 0);
            Assert.Equal("DISP01", result.Code);
            Assert.Single(result.ServicePoints);
        }

        [Fact]
        public async Task GetDisplayViaCode_ReturnsDisplay()
        {
            var sp = await QueueTestHelper.SeedServicePointAsync(_context);
            var created = await _displayMgr.CreateAsync(new QCoreDisplayCreateDto
            {
                Name = "Wall",
                Code = "WALL99",
                Marquee = "Hi",
                MappedServicePointsGuidList = new List<Guid> { sp.Guid }
            });

            var result = await _displayMgr.GetDisplayViaCode("WALL99");

            Assert.Equal(created.Guid, result.Guid);
        }

        [Fact]
        public async Task GetListAsync_ExcludesDeletedDisplays()
        {
            var sp = await QueueTestHelper.SeedServicePointAsync(_context);
            var active = await _displayMgr.CreateAsync(new QCoreDisplayCreateDto
            {
                Name = "Active",
                Code = "ACT1",
                Marquee = "",
                MappedServicePointsGuidList = new List<Guid> { sp.Guid }
            });
        
            _context.ChangeTracker.Clear();
            var removed = await _displayMgr.CreateAsync(new QCoreDisplayCreateDto
            {
                Name = "Gone",
                Code = "GONE1",
                Marquee = "",
                MappedServicePointsGuidList = new List<Guid> { sp.Guid }
            });
            _context.ChangeTracker.Clear();
            await _displayMgr.DeleteAsync(removed.Guid);
            _context.ChangeTracker.Clear();

            var result = await _displayMgr.GetListAsync();

            Assert.Contains(result, d => d.Guid == active.Guid);
            Assert.DoesNotContain(result, d => d.Guid == removed.Guid);
        }

        [Fact]
        public async Task GetQueuesAsync_ReturnsServingQueuesFromServicePoints()
        {
            var stack = ServicesTestHelper.CreateQueueStack(_context);
            var service = await stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("DispQ", "D"));
            var sp = await QueueTestHelper.SeedServicePointAsync(_context, "SP1");
            sp.Services = new List<Service> { service };
            await _context.SaveChangesAsync();

            var servingQueue = new Queue
            {
                Guid = Guid.NewGuid(),
                ServiceId = service.Id,
                QueueNumber = "D0001",
                StatusId = (int)QueueStatusEnum.Serving,
                CreateTimeUTC = ServicesTestHelper.DefaultInstant,
                WaitingTimeUTC = ServicesTestHelper.DefaultInstant,
                ServingTimeUTC = ServicesTestHelper.DefaultInstant,
                Remarks = ""
            };
            await _context.Queues.AddAsync(servingQueue);
            await _context.SaveChangesAsync();

            var spMgrMock = new Mock<IQCoreServicePointMgr>();
            spMgrMock
                .Setup(m => m.GetServingQueueAsync(It.IsAny<ServicePoint>()))
                .ReturnsAsync(servingQueue);

            var displayMgr = ServicesTestHelper.CreateDisplayMgr(_context, spMgrMock.Object);
            var display = await displayMgr.CreateAsync(new QCoreDisplayCreateDto
            {
                Name = "Queue Board",
                Code = "BOARD1",
                Marquee = "",
                MappedServicePointsGuidList = new List<Guid> { sp.Guid }
            });

            var result = await displayMgr.GetQueuesAsync(display.Guid);

            Assert.Single(result);
            Assert.Equal("D0001", result[0].QueueNumber);
        }

        [Fact]
        public async Task ListVideosAsync_WhenFolderMissing_ReturnsEmptySuccess()
        {
            var result = await _displayMgr.ListVideosAsync();

            Assert.True(result.Success);
            Assert.Empty(result.Files);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
