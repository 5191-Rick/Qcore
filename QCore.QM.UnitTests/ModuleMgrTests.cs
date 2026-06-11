using Microsoft.EntityFrameworkCore;
using Moq;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ModuleMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreModuleMgr _moduleMgr;

        public ModuleMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);

            var auditMgr = new QCoreAuditMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreAuditMgr>().Object,
                JwtTestHelper.CreateMockConfiguration());

            _moduleMgr = new QCoreModuleMgr(
                _context,
                QueueTestHelper.CreateMockLogger<QCoreModuleMgr>().Object,
                auditMgr);
        }

        [Fact]
        public async Task GetListAsync_ReturnsSeededModules()
        {
            var result = await _moduleMgr.GetListAsync();

            Assert.True(result.Count >= 8);
            Assert.Contains(result, m => m.Id == (int)ModuleEnum.ServicePoint);
        }

        [Fact]
        public async Task GetAsync_ByEnum_ReturnsModule()
        {
            var result = await _moduleMgr.GetAsync(ModuleEnum.Greeter);

            Assert.Equal((int)ModuleEnum.Greeter, result.Id);
            Assert.Equal("Greeter", result.Name);
        }

        [Fact]
        public async Task GetAccessibleModulesAsync_ReturnsOnlyPortalModules()
        {
            var result = await _moduleMgr.GetAccessibleModulesAsync();

            Assert.All(result, m => Assert.True(m.IsAccessibleInPortal));
            Assert.Contains(result, m => m.Id == (int)ModuleEnum.ServicePoint);
            Assert.DoesNotContain(result, m => m.Id == (int)ModuleEnum.Login);
        }

        [Fact]
        public async Task GetUserAccessibleModulesAsync_SuperAdmin_ReturnsAllAccessibleModules()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);
            user.IsSuperAdmin = true;
            await _context.SaveChangesAsync();

            var accessible = await _moduleMgr.GetAccessibleModulesAsync();
            var result = await _moduleMgr.GetUserAccessibleModulesAsync(user);

            Assert.Equal(accessible.Count, result.Count);
        }

        [Fact]
        public async Task GetUserAccessibleModulesAsync_WithAssignedModule_ReturnsOnlyAssigned()
        {
            var user = await JwtTestHelper.SeedUserWithModulesAsync(
                _context, ModuleEnum.ServicePoint, ModuleEnum.Report);

            var result = await _moduleMgr.GetUserAccessibleModulesAsync(user);

            Assert.Equal(2, result.Count);
            Assert.Contains(result, m => m.Id == (int)ModuleEnum.ServicePoint);
            Assert.Contains(result, m => m.Id == (int)ModuleEnum.Report);
            Assert.DoesNotContain(result, m => m.Id == (int)ModuleEnum.Greeter);
        }

        [Fact]
        public async Task GetUserAccessibleModulesAsync_NoModules_ReturnsEmpty()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _moduleMgr.GetUserAccessibleModulesAsync(user);

            Assert.Empty(result);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
