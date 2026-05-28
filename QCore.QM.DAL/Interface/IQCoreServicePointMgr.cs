using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreServicePointMgr
    {
        public Task<List<ServicePoint>> GetListAsync();
        public Task<ServicePoint> GetAsync(int id);
        public Task<ServicePoint> GetAsync(Guid guid);
        public Task<ServicePoint> CreateAsync(QCoreServicePointCreateDto data);
        public Task<ServicePoint> EditAsync(QCoreServicePointEditDto data);
        public Task<bool> DeleteAsync(Guid guid);


        public Task<List<Queue>> GetQueueListAsync(Guid guid);
        public Task<List<Queue>> GetStoredQueueListAsync(Guid guid);
        public Task<List<Queue>> GetMissQueueListAsync(Guid guid);
        public Task<List<Queue>> GetEndedQueueListAsync(Guid guid);
        public Task<List<Service>> GetServiceList(Guid guid);
        public Task<Queue?> GetServingQueueAsync(ServicePoint servicePoint);
        Task<Queue?> CreateQueueAsync(Guid guid, Guid serviceGuid, string remarks, User user);
        Task<Queue?> EditQueueRemarksAsync(Guid guid, Guid queueGuid, string remarks, User user);
        Task<Queue?> CallNextQueueAsync(Guid guid, User user);  
        Task<Queue> CallQueueAsync(Guid guid, Guid queueGuid, User user);  
        Task<Queue> MissQueueAsync(Guid guid, User user);  
        Task<Queue> StoreQueueAsync(Guid guid, User user);  
        Task<Queue> ReactivateQueueAsync(Guid guid, Guid queueGuid, User user);
        Task<Queue> ReactivateAndCallQueueAsync(Guid guid, Guid queueGuid, User user);

        Task<Queue> EndQueueAsync(Guid guid, User user);  
        Task<Queue> TransferQueueAsync(Guid guid, Guid serviceGuid, User user);  

    }
}
