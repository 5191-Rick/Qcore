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
    public interface IQCoreServicePointMgr
    {
        public Task<QCoreServicePointDto> Get(Guid guid);
        public Task<QCoreServicePointDto> Create(QCoreServicePointCreateDto data);
        public Task<QCoreServicePointDto> Edit(QCoreServicePointEditDto data);
        public Task<bool> Delete(Guid guid);
    }
}
