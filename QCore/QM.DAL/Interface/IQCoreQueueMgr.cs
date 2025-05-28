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
        public Task<List<QCoreQueue>> GetListAsync();
        public Task<QCoreQueue> GetAsync(long id);
        public Task<QCoreQueue> GetAsync(Guid guid);
        Task<QCoreQueue> CreateQueueAsync(QCoreService service, string queueNumber, QCoreQueue? prevQueue = null);

        Task<QCoreQueue> ChangeQueueStatusAsync(QCoreQueue queue, QueueStatusEnum status);
        Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status);
    }
}
