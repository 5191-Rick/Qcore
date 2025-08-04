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
    public interface IQCoreQueueMgr
    {
        public Task<List<Queue>> GetListAsync();
        public Task<Queue> GetAsync(long id);
        public Task<Queue> GetAsync(Guid guid);
        Task<Queue> CreateQueueAsync(Service service, string queueNumber, Queue? prevQueue = null);

        Task<Queue> ChangeQueueStatusAsync(Queue queue, QueueStatusEnum status);
        Task<Queue> ChangeQueueStatusAndSaveAsync(Queue queue, QueueStatusEnum status);
    }
}
