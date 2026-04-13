using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreGreeterMgr
    {
        Task<Queue?> CreateQueueAsync(Guid serviceGuid, string remarks, User user);
        public Task<List<Queue>> GetQueueListAsync(string queueNumberFilter);
        Task<Queue?> EditQueueRemarksAsync(Guid queueGuid, string remarks, User user);
        Task<Queue?> AddQueueRemarksAsync(Guid queueGuid, string remarks, User user);
    }
}
