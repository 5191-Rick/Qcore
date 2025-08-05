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
        public Task<List<Service>> GetServiceList(Guid guid);
        public Task<Queue?> GetServingQueueAsync(ServicePoint servicePoint);
        Task<Queue?> CreateQueueAsync(Guid guid, Guid serviceGuid);
        Task<Queue?> CallNextQueueAsync(Guid guid);  
        Task<Queue> CallQueueAsync(Guid guid, Guid queueGuid);  
        Task<Queue> MissQueueAsync(Guid guid);  
        Task<Queue> StoreQueueAsync(Guid guid);  
        Task<Queue> ReactivateQueueAsync(Guid guid, Guid queueGuid);  
        Task<Queue> EndQueueAsync(Guid guid);  
        Task<Queue> TransferQueueAsync(Guid guid, Guid serviceGuid);  

    }
}
