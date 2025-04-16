using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QCore.QM.DTO;

namespace QCore.QM.DAL.Interface
{
    public interface IQueueMgr
    {
        Task<QueueDto?> CallNextAsync();
        Task<QueueDto> AddQueue();
        public Task<List<QueueDto>> GetQueues();
    }
}
