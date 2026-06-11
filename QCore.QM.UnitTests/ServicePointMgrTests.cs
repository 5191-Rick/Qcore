using Microsoft.EntityFrameworkCore;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ServicePointMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreServicePointMgr _mgr;
        private readonly QCoreServiceMgr _serviceMgr;

        public ServicePointMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            var stack = Phase3TestHelper.CreateQueueStack(_context);
            _serviceMgr = stack.ServiceMgr;
            _mgr = new QCoreServicePointMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreServicePointMgr>().Object,
                stack.ServiceMgr,
                stack.QueueMgr);
        }

        private async Task<ServicePoint> CreateServicePointWithServiceAsync(
            Service service, string name = "Counter 1", int priority = 1)
        {
            var dto = new QCoreServicePointCreateDto
            {
                Name = name,
                MappedServicesList = new List<QCoreServicePointMappedServiceDto>
                {
                    new() { Guid = service.Guid, Priority = priority }
                }
            };

            var sp = await _mgr.CreateAsync(dto);
            // Mimic a fresh per-request context: managers are not designed to share
            // a tracked graph across multiple operations within one DbContext.
            _context.ChangeTracker.Clear();
            return sp;
        }

        [Fact]
        public async Task CreateAsync_WithMappedServices_PersistsServicePointAndMappings()
        {
            var serviceA = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var serviceB = await QueueTestHelper.SeedServiceAsync(_context, "Billing", "B");

            var dto = new QCoreServicePointCreateDto
            {
                Name = "Counter 1",
                MappedServicesList = new List<QCoreServicePointMappedServiceDto>
                {
                    new() { Guid = serviceA.Guid, Priority = 1 },
                    new() { Guid = serviceB.Guid, Priority = 2 }
                }
            };

            var result = await _mgr.CreateAsync(dto);

            Assert.True(result.Id > 0);
            Assert.Equal("Counter 1", result.Name);
            Assert.Equal(2, result.ServicePointServiceMappings.Count);
        }

        [Fact]
        public async Task GetAsync_ByGuid_ReturnsServicePoint()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);

            var result = await _mgr.GetAsync(sp.Guid);

            Assert.Equal(sp.Id, result.Id);
        }

        [Fact]
        public async Task GetAsync_InvalidGuid_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mgr.GetAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task GetAsync_DeletedServicePoint_ThrowsInvalidOperationException()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);
            await _mgr.DeleteAsync(sp.Guid);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mgr.GetAsync(sp.Guid));
        }

        [Fact]
        public async Task GetListAsync_ExcludesDeletedServicePoints()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var active = await CreateServicePointWithServiceAsync(service, "Active");
            var removed = await CreateServicePointWithServiceAsync(service, "Removed");
            await _mgr.DeleteAsync(removed.Guid);
            _context.ChangeTracker.Clear();

            var result = await _mgr.GetListAsync();

            Assert.Contains(result, sp => sp.Guid == active.Guid);
            Assert.DoesNotContain(result, sp => sp.Guid == removed.Guid);
        }

        [Fact]
        public async Task DeleteAsync_SoftDeletesServicePoint()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);

            var result = await _mgr.DeleteAsync(sp.Guid);

            Assert.True(result);
            var fromDb = await _context.ServicePoints.AsNoTracking()
                .SingleAsync(s => s.Id == sp.Id);
            Assert.True(fromDb.IsDeleted);
        }

        [Fact]
        public async Task EditAsync_UpdatesNameAndRemapsServices()
        {
            var serviceA = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var serviceB = await QueueTestHelper.SeedServiceAsync(_context, "Billing", "B");
            var sp = await CreateServicePointWithServiceAsync(serviceA, "Counter 1");

            var editDto = new QCoreServicePointEditDto
            {
                Guid = sp.Guid,
                Name = "Counter 1 Renamed",
                MappedServicesList = new List<QCoreServicePointMappedServiceDto>
                {
                    new() { Guid = serviceB.Guid, Priority = 5 }
                }
            };

            var result = await _mgr.EditAsync(editDto);

            Assert.Equal("Counter 1 Renamed", result.Name);
            Assert.Single(result.ServicePointServiceMappings);
            Assert.Equal(serviceB.Id, result.ServicePointServiceMappings.First().ServiceId);
        }

        [Fact]
        public async Task GetServiceList_ReturnsMappedServices()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);

            var result = await _mgr.GetServiceList(sp.Guid);

            Assert.Single(result);
            Assert.Equal(service.Id, result[0].Id);
        }

        [Fact]
        public async Task CreateQueueAsync_CreatesWaitingQueueWithGeneratedNumber()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var queue = await _mgr.CreateQueueAsync(sp.Guid, service.Guid, "first", user);

            Assert.NotNull(queue);
            Assert.Equal((int)QueueStatusEnum.Waiting, queue!.StatusId);
            Assert.StartsWith("A", queue.QueueNumber);
        }

        [Fact]
        public async Task GetQueueListAsync_ReturnsWaitingQueuesSortedByPriority()
        {
            // Two services with different priorities so the manager's priority-ordered
            // set keeps both (a fixed clock gives identical timestamps, so distinct
            // priorities are what differentiate them).
            var serviceA = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var serviceB = await QueueTestHelper.SeedServiceAsync(_context, "Billing", "B");
            var dto = new QCoreServicePointCreateDto
            {
                Name = "Counter 1",
                MappedServicesList = new List<QCoreServicePointMappedServiceDto>
                {
                    new() { Guid = serviceA.Guid, Priority = 1 },
                    new() { Guid = serviceB.Guid, Priority = 2 }
                }
            };
            var sp = await _mgr.CreateAsync(dto);
            _context.ChangeTracker.Clear();
            var user = await QueueTestHelper.SeedUserAsync(_context);

            await _mgr.CreateQueueAsync(sp.Guid, serviceB.Guid, "low priority", user);
            await _mgr.CreateQueueAsync(sp.Guid, serviceA.Guid, "high priority", user);
            _context.ChangeTracker.Clear();

            var result = await _mgr.GetQueueListAsync(sp.Guid);

            Assert.Equal(2, result.Count);
            Assert.All(result, q => Assert.Equal((int)QueueStatusEnum.Waiting, q.StatusId));
            // Priority 1 (serviceA) should be ahead of priority 2 (serviceB)
            Assert.Equal(serviceA.Id, result[0].ServiceId);
        }

        [Fact]
        public async Task EditQueueRemarksAsync_UpdatesRemarks()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);
            var queue = await _mgr.CreateQueueAsync(sp.Guid, service.Guid, "old", user);

            var edited = await _mgr.EditQueueRemarksAsync(sp.Guid, queue!.Guid, "new remarks", user);

            Assert.Equal("new remarks", edited!.Remarks);
        }

        [Fact]
        public async Task CallNextQueueAsync_NoWaitingQueue_ReturnsNull()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _mgr.CallNextQueueAsync(sp.Guid, user);

            Assert.Null(result);
        }

        [Fact]
        public async Task CallNextQueueAsync_WithWaitingQueue_MarksQueueServing()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);
            await _mgr.CreateQueueAsync(sp.Guid, service.Guid, "q1", user);
            _context.ChangeTracker.Clear();

            var called = await _mgr.CallNextQueueAsync(sp.Guid, user);

            Assert.NotNull(called);
            Assert.Equal((int)QueueStatusEnum.Serving, called!.StatusId);
        }

        [Fact]
        public async Task MissQueueAsync_WhenNotServing_ThrowsInvalidOperationException()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mgr.MissQueueAsync(sp.Guid, user));
        }

        [Fact]
        public async Task StoreQueueAsync_WhenNotServing_ThrowsInvalidOperationException()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mgr.StoreQueueAsync(sp.Guid, user));
        }

        [Fact]
        public async Task EndQueueAsync_WhenNotServing_ThrowsInvalidOperationException()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context);
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mgr.EndQueueAsync(sp.Guid, user));
        }

        [Fact]
        public async Task ReactivateQueueAsync_NonStoredQueue_ThrowsArgumentException()
        {
            var service = await QueueTestHelper.SeedServiceAsync(_context, "Enquiry", "A");
            var sp = await CreateServicePointWithServiceAsync(service);
            var user = await QueueTestHelper.SeedUserAsync(_context);
            var queue = await _mgr.CreateQueueAsync(sp.Guid, service.Guid, "q1", user);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _mgr.ReactivateQueueAsync(sp.Guid, queue!.Guid, user));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
