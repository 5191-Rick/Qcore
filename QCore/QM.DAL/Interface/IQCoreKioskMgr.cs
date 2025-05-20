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
        public Task<QCoreKioskDto> Get(Guid guid);
        public Task<QCoreKioskDto> Create(QCoreKioskCreateDto data);
        public Task<QCoreKioskDto> Edit(QCoreKioskEditDto data);
        public Task<bool> Delete(Guid guid);

        public Task<List<QCoreServiceCompactDto>> GetServices(Guid guid);
    }
}
