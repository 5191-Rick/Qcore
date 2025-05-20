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
        public Task<QCoreServiceDto> Get(Guid guid);
        public Task<QCoreServiceDto> Create(QCoreServiceCreateDto data);
        public Task<QCoreServiceDto> Edit(QCoreServiceEditDto data);
        public Task<bool> Delete(Guid guid);
    }
}
