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
        Task<QCoreQueueDto?> CallNextAsync();  //Should only be temp, move this to counter mgr
        Task<QCoreQueueDto> AddQueue();
        public Task<List<QCoreQueueDto>> GetQueues();

        Task<QCoreQueue?> GetNextQueueAsync();

        QCoreQueue ChangeQueueStatus(QCoreQueue queue, QueueStatusEnum status);
        Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status);
    }
}
