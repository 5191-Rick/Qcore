using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.Helper;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreServicePointMgr
    {
        public Task<List<QCoreServicePoint>> GetListAsync();
        public Task<QCoreServicePoint> GetAsync(int id);
        public Task<QCoreServicePoint> GetAsync(Guid guid);
        public Task<QCoreServicePoint> CreateAsync(QCoreServicePointCreateDto data);
        public Task<QCoreServicePoint> EditAsync(QCoreServicePointEditDto data);
        public Task<bool> DeleteAsync(Guid guid);


        public Task<List<QCoreQueue>> GetQueueListAsync(Guid guid);
        public Task<List<QCoreQueue>> GetStoredQueueListAsync(Guid guid);
        public Task<List<QCoreService>> GetServiceList(Guid guid);
        public Task<QCoreQueue?> GetServingQueueAsync(QCoreServicePoint servicePoint);
        Task<QCoreQueue?> CreateQueueAsync(Guid guid, Guid serviceGuid);
        Task<QCoreQueue?> CallNextQueueAsync(Guid guid);  
        Task<QCoreQueue> CallQueueAsync(Guid guid, Guid queueGuid);  
        Task<QCoreQueue> MissQueueAsync(Guid guid);  
        Task<QCoreQueue> StoreQueueAsync(Guid guid);  
        Task<QCoreQueue> ReactivateQueueAsync(Guid guid, Guid queueGuid);  
        Task<QCoreQueue> EndQueueAsync(Guid guid);  
        Task<QCoreQueue> TransferQueueAsync(Guid guid, Guid serviceGuid);  

    }
}
