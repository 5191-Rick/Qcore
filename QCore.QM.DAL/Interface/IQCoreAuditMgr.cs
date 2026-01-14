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

        Task<T> RecordDataForCreationAuditAsync<T, ObjectType>(T audit, ObjectType creationData) where T: AuditBase;
        Task<T> RecordDataForCreationAuditAsyncAndSaveAsync<T, ObjectType>(T audit, ObjectType creationData) where T: AuditBase;

        Task<T> RecordCreatedActivityAuditAsync<T, ObjectType>(T audit, ObjectType createdObject) where T: AuditBase;
        Task<T> RecordCreatedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType createdObject) where T: AuditBase;

        Task<T> RecordModifiedActivityAuditAsync<T, ObjectType>(T audit, ObjectType oldValue, ObjectType newValue) where T: AuditBase;
        Task<T> RecordModifiedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType oldValue, ObjectType newValue) where T: AuditBase;

        Task<T> RecordDataForModificationAuditAsync<T, ObjectType>(T audit, ObjectType modificationData) where T: AuditBase;
        Task<T> RecordDataForModificationAuditAsyncAndSaveAsync<T, ObjectType>(T audit, ObjectType modificationData) where T: AuditBase;

        Task<T> RecordDeletedActivityAuditAsync<T, ObjectType>(T audit, ObjectType deletedObject) where T: AuditBase;
        Task<T> RecordDeletedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType deletedObject) where T: AuditBase;

        Task<T> RecordNotificationAuditAsync<T>(T notificationAudit) where T: NotificationAuditBase;
        Task<T> RecordNotificationAuditAndSaveAsync<T>(T notificationAudit) where T: NotificationAuditBase;
    }
}
