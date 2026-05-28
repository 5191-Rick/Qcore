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
        public Task<Queue> EditQueueRemarksAsync(Queue queue, string newRemarks, User? user);
        Task<Queue> CreateQueueViaServicePointAsync(Service service, string queueNumber, string remarks, User? user, ServicePoint servicePoint);
        Task<Queue> CreateQueueViaKioskAsync(Service service, string queueNumber, string remarks, Kiosk kiosk);
        Task<Queue> CreateQueueViaGreeterAsync(Service service, string queueNumber, string remarks, User user);
        Task<Queue> CreateQueueViaAppointmentCheckinAsync(Appointment appt, string queueNumber, string remarks);
        Task<Queue> CallQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        Task<Queue> EndQueueAsync(Queue queue, User? user, ServicePoint servicePoint);
        Task<Queue> MissQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        Task<Queue> StoreQueueAsync(Queue queue, User? user, ServicePoint servicePoint);  
        Task<Queue> TransferQueueAsync(Queue queue, Service toService, User? user, ServicePoint servicePoint);
        Task<Queue> ReactivateQueueAsync(Queue queue, User? user, ServicePoint servicePoint);
        Task<Queue> ReactivateAndCallQueueAsync(Queue queue, User? user, ServicePoint servicePoint);

        Task<int> GetQueuePositionAsync(Queue queue);
        Task ArchiveQueuesAsync();  
        Task CleanupQueuesAndServicesAsync();  
        public Task<List<Queue>> SearchActiveQueues(string queueNumberFilter);
    }
}
