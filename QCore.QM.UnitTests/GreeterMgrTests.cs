using Microsoft.EntityFrameworkCore;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class GreeterMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreGreeterMgr _greeterMgr;
        private readonly ServicesTestHelper.QueueStack _stack;

        public GreeterMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            _stack = ServicesTestHelper.CreateQueueStack(_context);
            _greeterMgr = new QCoreGreeterMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreGreeterMgr>().Object,
                _stack.ServiceMgr,
                _stack.QueueMgr);
        }

        [Fact]
        public async Task GetQueueListAsync_WithFilter_ReturnsMatchingQueues()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("Greet", "G"));
            var user = await QueueTestHelper.SeedUserAsync(_context);
            await _greeterMgr.CreateQueueAsync(service.Guid, "", user);

            var result = await _greeterMgr.GetQueueListAsync("G");

            Assert.NotEmpty(result);
            Assert.All(result, q => Assert.Contains("G", q.QueueNumber));
        }

        [Fact]
        public async Task CreateQueueAsync_CreatesWaitingQueueWithGeneratedNumber()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto("WalkIn", "W"));
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _greeterMgr.CreateQueueAsync(service.Guid, "guest", user);

            Assert.NotNull(result);
            Assert.Equal((int)QueueStatusEnum.Waiting, result!.StatusId);
            Assert.StartsWith("W", result.QueueNumber);
            Assert.Equal("guest", result.Remarks);

            var journey = await _context.QueueJourneys
                .FirstOrDefaultAsync(j =>
                    j.QueueId == result.Id &&
                    j.QueueJourneyActionId == (int)QueueJourneyActionEnum.Create);
            Assert.NotNull(journey);
            Assert.Equal(user.Id, journey.UserId);
        }

        [Fact]
        public async Task EditQueueRemarksAsync_UpdatesRemarks()
        {
            var service = await _stack.ServiceMgr.CreateAsync(
                ServicesTestHelper.ValidServiceCreateDto());
            var user = await QueueTestHelper.SeedUserAsync(_context);
            var queue = await _greeterMgr.CreateQueueAsync(service.Guid, "old", user);

            var result = await _greeterMgr.EditQueueRemarksAsync(queue!.Guid, "new", user);

            Assert.Equal("new", result?.Remarks);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
