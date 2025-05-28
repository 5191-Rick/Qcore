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
    public interface IQCoreQueueStatusMgr
    {
        public Task<List<QCoreQueueStatus>> GetListAsync();
        public Task<QCoreQueueStatus> GetAsync(int id);
        public Task<QCoreQueueStatus> GetAsync(QueueStatusEnum enumValue);
    }
}
