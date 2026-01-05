using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.Identity;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreUserMgr
    {
        public Task<List<User>> GetListAsync();
        public Task<User> GetAsync(int id);
        public Task<User> GetAsync(Guid guid);
        public Task<User?> FindByUsernameAsync(string username);
        public Task<bool> HasModulePermissionAsync(Guid guid, ModuleEnum module);
        public Task<User> CreateAsync(RegisterRequestDto data);
        public Task<User> EditAsync(EditUserRequestDto data);
        public Task<User> ChangePasswordAsync(User user, ChangePasswordDto data);
        public Task<User> AdminChangePasswordAsync(AdminChangePasswordDto data);
        public Task<bool> DeleteAsync(Guid guid);
    }
}
