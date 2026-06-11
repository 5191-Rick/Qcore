using Microsoft.EntityFrameworkCore;
using QCore.QM.Common;
using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class UserMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly QCoreUserMgr _userMgr;

        public UserMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            _userMgr = JwtTestHelper.CreateUserMgr(_context);
        }

        [Fact]
        public async Task GetAsync_ByGuid_WithValidUser_ReturnsUser()
        {
            var seeded = await QueueTestHelper.SeedUserAsync(_context, "Alice");

            var result = await _userMgr.GetAsync(seeded.Guid);

            Assert.Equal(seeded.Id, result.Id);
            Assert.Equal("Alice", result.DisplayName);
        }

        [Fact]
        public async Task GetAsync_ByGuid_WithInvalidGuid_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _userMgr.GetAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task GetAsync_ByGuid_WithDeletedUser_ThrowsInvalidOperationException()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);
            user.IsDeleted = true;
            await _context.SaveChangesAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userMgr.GetAsync(user.Guid));
        }

        [Fact]
        public async Task GetListAsync_ExcludesDeletedUsers()
        {
            await QueueTestHelper.SeedUserAsync(_context, "Active");
            var deleted = await QueueTestHelper.SeedUserAsync(_context, "Gone");
            deleted.IsDeleted = true;
            _context.Users.Update(deleted);
            await _context.SaveChangesAsync();

            var result = await _userMgr.GetListAsync();

            Assert.Contains(result, u => u.DisplayName == "Active");
            Assert.DoesNotContain(result, u => u.DisplayName == "Gone");
        }

        [Fact]
        public async Task HasModulePermissionAsync_SuperAdmin_ReturnsTrue()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);
            user.IsSuperAdmin = true;
            await _context.SaveChangesAsync();

            var hasPermission = await _userMgr.HasModulePermissionAsync(
                user.Guid, ModuleEnum.Configuration);

            Assert.True(hasPermission);
        }

        [Fact]
        public async Task HasModulePermissionAsync_WithAssignedModule_ReturnsTrue()
        {
            var user = await JwtTestHelper.SeedUserWithModulesAsync(
                _context, ModuleEnum.Greeter);

            var hasPermission = await _userMgr.HasModulePermissionAsync(
                user.Guid, ModuleEnum.Greeter);

            Assert.True(hasPermission);
        }

        [Fact]
        public async Task HasModulePermissionAsync_WithoutModule_ReturnsFalse()
        {
            var user = await JwtTestHelper.SeedUserWithModulesAsync(
                _context, ModuleEnum.Greeter);

            var hasPermission = await _userMgr.HasModulePermissionAsync(
                user.Guid, ModuleEnum.Report);

            Assert.False(hasPermission);
        }

        [Fact]
        public async Task DeleteAsync_SoftDeletesUser()
        {
            var user = await QueueTestHelper.SeedUserAsync(_context);

            var result = await _userMgr.DeleteAsync(user.Guid);

            Assert.True(result);
            var fromDb = await _context.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id);
            Assert.True(fromDb.IsDeleted);
        }

        [Fact]
        public async Task FindByUsernameAsync_WithExistingUser_ReturnsUser()
        {
            var seeded = await QueueTestHelper.SeedUserAsync(_context);
            // Store matches on NormalizedUserName; mgr passes the value through without normalizing.
            var result = await _userMgr.FindByUsernameAsync(seeded.NormalizedUserName!);

            Assert.NotNull(result);
            Assert.Equal(seeded.Id, result!.Id);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
