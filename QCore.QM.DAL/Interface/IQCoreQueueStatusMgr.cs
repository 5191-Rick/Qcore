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
    public interface IQCoreQueueStatusMgr
    {
        public Task<List<QueueStatus>> GetListAsync();
        public Task<QueueStatus> GetAsync(int id);
        public Task<QueueStatus> GetAsync(QueueStatusEnum enumValue);
    }
}
