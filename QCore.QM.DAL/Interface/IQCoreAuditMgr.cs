using Microsoft.AspNetCore.Http;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.Audit;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreAuditMgr
    {
        //Task<AuditEmailDto> RecordEmailAudit(string toList, string ccList, string bccList, string title, string content, bool isSent, int templateId, string attachmentFileName);
        Task<T> RecordActivityAuditAsync<T>(T audit) where T: AuditBase;
        Task<T> RecordActivityAuditAndSaveAsync<T>(T audit) where T: AuditBase;
    }
}
