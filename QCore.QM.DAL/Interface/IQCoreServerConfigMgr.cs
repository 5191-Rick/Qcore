using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreServerConfigMgr
    {
        public Task<List<ServerConfig>> GetListAsync();
        public Task<ServerConfig> GetAsync(int id);
        public Task<ServerConfig> GetAsync(ServerConfigEnum configEnum);
        public Task<ServerConfig> EditAsync(ServerConfig data);

        public Task<TimeOnly> GetArchivingTimeAsync();
        public Task<TimeOnly> GetCleanupQueuesAndServicesTime();
    }
}
