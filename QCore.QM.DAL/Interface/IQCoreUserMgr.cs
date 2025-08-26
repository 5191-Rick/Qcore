using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreUserMgr
    {
        public Task<List<User>> GetListAsync();
        public Task<User> GetAsync(int id);
        public Task<User> GetAsync(Guid guid);
        public Task<User> CreateAsync(QCoreKioskCreateDto data);
        public Task<User> EditAsync(QCoreKioskEditDto data);
    }
}
