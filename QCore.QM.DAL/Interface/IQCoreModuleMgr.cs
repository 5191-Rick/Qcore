using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreModuleMgr
    {
        public Task<List<Module>> GetListAsync();
        public Task<Module> GetAsync(ModuleEnum e);

        public Task<List<Module>> GetAccessibleModulesAsync();
        public Task<List<Module>> GetUserAccessibleModulesAsync(User user);
    }
}
