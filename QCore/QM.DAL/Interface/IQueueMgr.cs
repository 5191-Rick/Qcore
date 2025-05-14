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
    public interface IQueueMgr
    {
        Task<QueueDto?> CallNextAsync();  //Should only be temp, move this to counter mgr
        Task<QueueDto> AddQueue();
        public Task<List<QueueDto>> GetQueues();

        Task<QCoreQueue?> GetNextQueueAsync();

        QCoreQueue ChangeQueueStatus(QCoreQueue queue, QueueStatusEnum status);
        Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status);


        public QCore.QM.Database.QCoreQueue NewBasicQueue(int statusId);
        public string GenerateQueueNumber(Instant now);
    }
}
