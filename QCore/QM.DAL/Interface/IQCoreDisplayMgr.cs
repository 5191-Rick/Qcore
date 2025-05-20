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
        public Task<QCoreDisplayDto> Get(Guid guid);
        public Task<QCoreDisplayDto> Create(QCoreDisplayCreateDto data);
        public Task<QCoreDisplayDto> Edit(QCoreDisplayEditDto data);
        public Task<bool> Delete(Guid guid);

        public Task<List<QCoreQueueDto>> GetQueues(Guid displayGuid);
    }
}
