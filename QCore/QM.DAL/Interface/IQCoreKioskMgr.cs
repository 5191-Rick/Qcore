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
    public interface IQCoreKioskMgr
    {
        public Task<List<QCoreKiosk>> GetListAsync();
        public Task<QCoreKiosk> GetAsync(int id);
        public Task<QCoreKiosk> GetAsync(Guid guid);
        public Task<QCoreKiosk> CreateAsync(QCoreKioskCreateDto data);
        public Task<QCoreKiosk> EditAsync(QCoreKioskEditDto data);
        public Task<bool> DeleteAsync(Guid guid);
    }
}
