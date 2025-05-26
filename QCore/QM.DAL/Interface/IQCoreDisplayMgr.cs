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
    public interface IQCoreDisplayMgr
    {
        public Task<List<QCoreDisplay>> GetListAsync();
        public Task<QCoreDisplay> GetAsync(int id);
        public Task<QCoreDisplay> GetAsync(Guid guid);
        public Task<QCoreDisplay> CreateAsync(QCoreDisplayCreateDto data);
        public Task<QCoreDisplay> EditAsync(QCoreDisplayEditDto data);
        public Task<bool> DeleteAsync(Guid guid);

        public Task<List<QCoreQueue>> GetQueuesAsync(Guid displayGuid);
        public Task<List<QCoreQueue>> GetMissedQueuesAsync(Guid displayGuid);
    }
}
