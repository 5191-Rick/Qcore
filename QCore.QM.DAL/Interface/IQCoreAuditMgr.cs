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
        Task<AuditDto> RecordActivityAudit(string description, WebActivityTypeEnum webActivityTypeEnum, ModuleEnum moduleEnum);
        Task<AuditDto> RecordCreatedActivityAudit<T>(string descriptionPrefix, ModuleEnum moduleEnum, T? value);
        Task<AuditDto> RecordModifiedActivityAudit<T>(string descriptionPrefix, ModuleEnum moduleEnum, T? oldValue, T? newValue);
        Task<AuditDto> RecordLoginActivityAudit(int accountId);
    }
}
