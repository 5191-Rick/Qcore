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
    public interface IQCoreServiceMgr
    {
        public Task<List<QCoreService>> GetListAsync();
        public Task<QCoreService> GetAsync(int id);
        public Task<QCoreService> GetAsync(Guid guid);
        public Task<QCoreService> CreateAsync(QCoreServiceCreateDto data);
        public Task<QCoreService> EditAsync(QCoreServiceEditDto data);
        public Task<bool> DeleteAsync(Guid guid);


        public Task<string> GenerateNextQueueNumber(QCoreService service);
        public Task<string> GenerateNextQueueNumberAndSaveAsync(QCoreService service);
    }
}
