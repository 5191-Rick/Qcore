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

        Task<Queue?> GetNextQueueAsync();

        Queue ChangeQueueStatus(Queue queue, QueueStatusEnum status);
        Task<Queue> ChangeQueueStatusAndSaveAsync(Queue queue, QueueStatusEnum status);


        public QCore.QM.Database.Queue NewBasicQueue(int statusId);
        public string GenerateQueueNumber(Instant now);
    }
}
