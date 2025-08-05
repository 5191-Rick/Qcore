using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.Helper;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreDisplayMgr
    {
        public Task<List<Display>> GetListAsync();
        public Task<Display> GetAsync(int id);
        public Task<Display> GetAsync(Guid guid);
        public Task<Display> CreateAsync(QCoreDisplayCreateDto data);
        public Task<Display> EditAsync(QCoreDisplayEditDto data);
        public Task<bool> DeleteAsync(Guid guid);

        public Task<List<Queue>> GetQueuesAsync(Guid displayGuid);
        public Task<List<Queue>> GetMissedQueuesAsync(Guid displayGuid);
    }
}
