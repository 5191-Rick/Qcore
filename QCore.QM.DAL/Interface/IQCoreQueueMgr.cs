using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreQueueMgr
    {
        public Task<List<Queue>> GetListAsync();
        public Task<Queue> GetAsync(long id);
        public Task<Queue> GetAsync(Guid guid);
        public Task<Queue> CreateQueueViaServicePointAsync(Service service, string queueNumber, string remarks, User? user, ServicePoint servicePoint);
        public Task<Queue> CreateQueueViaKioskAsync(Service service, string queueNumber, string remarks, Kiosk kiosk);
        public Task<Queue> CreateQueueViaGreeterAsync(Service service, string queueNumber, string remarks, User user);
        public Task<Queue> CallQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        public Task<Queue> EndQueueAsync(Queue queue, User? user, ServicePoint servicePoint);
        public Task<Queue> MissQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        public Task<Queue> StoreQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        public Task<Queue> TransferQueueAsync(Queue queue, Service toService, User? user, ServicePoint servicePoint);
        public Task<Queue> ReactivateQueueAsync(Queue queue, User? user, ServicePoint servicePoint);
        public Task<int> GetQueuePositionAsync(Queue queue);
        public Task ArchiveQueuesAsync();  

        public Task<List<Queue>> SearchActiveQueues(string queueNumberFilter);
    }
}
