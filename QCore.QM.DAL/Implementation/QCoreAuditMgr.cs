using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.Common;
using QCore.QM.Common.QM.Helper;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Audit;
using QCore.QM.DTO.DataModel;
using System.Text.RegularExpressions;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreAuditMgr : IQCoreAuditMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreAuditMgr> _logger;
        private readonly IConfiguration _configuration;

        private readonly Guid _trackingGuid; //Used to track which set of audits belong to a single request

        public QCoreAuditMgr(QCoreContext context, 
            ILogger<QCoreAuditMgr> logger,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;

            _trackingGuid = Guid.NewGuid();
        }

        public async Task<T> RecordActivityAuditAsync<T>(T audit) where T: AuditBase
        {
            audit.SetTrackingGuid(_trackingGuid);

            var auditEntity = (await _context.Set<T>().AddAsync(audit)).Entity;
            _logger.LogDebug(audit.Description);

            return auditEntity;
        }

        public async Task<T> RecordActivityAuditAndSaveAsync<T>(T audit) where T: AuditBase
        {
            var auditEntity = await RecordActivityAuditAsync<T>(audit);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordCreatedActivityAuditAsync<T, ObjectType>(T audit, ObjectType createdObject) where T: AuditBase
        {
            if (audit.AuditTypeId != (int)AuditTypeEnum.Create)
            {
                throw new InvalidOperationException("Attempting to record a creating activity on a non-creating audit!");
            }

            if(createdObject == null)
            {
                throw new ArgumentException("Created Object is not provided for audit!");
            }

            //Append created object data to description
            var values = ValueExtracter.ExtractValuesAsString(createdObject);
            audit.Description += "\n\n" + values;

            var auditEntity = await RecordActivityAuditAsync(audit);

            return auditEntity;
        }

        public async Task<T> RecordCreatedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType createdObject) where T: AuditBase
        {
            var auditEntity = await RecordCreatedActivityAuditAsync<T, ObjectType>(audit, createdObject);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordModifiedActivityAuditAsync<T, ObjectType>(T audit, ObjectType oldValue, ObjectType newValue) where T: AuditBase
        {
            if (audit.AuditTypeId != (int)AuditTypeEnum.Modify)
            {
                throw new InvalidOperationException("Attempting to record a modifying activity on a non-modifying audit!");
            }

            if(oldValue == null && newValue == null)
            {
                throw new ArgumentException("Pre-Modified and Modified Objects are not provided for audit!");
            }

            if(oldValue == null)
            {
                throw new ArgumentException("Pre-Modified Object is not provided for audit!");
            }

            if(newValue == null)
            {
                throw new ArgumentException("Modified Object is not provided for audit!");
            }

            //Append changes to object data to description
            var valuesChanges = Comparision.Compare(oldValue, newValue);
            audit.Description += "\n\n" + valuesChanges;

            var auditEntity = await RecordActivityAuditAsync(audit);

            return auditEntity;
        }

        public async Task<T> RecordDataForCreationAuditAsync<T, ObjectType>(T audit, ObjectType creationData) where T: AuditBase
        {
            if (audit.AuditTypeId != (int)AuditTypeEnum.CreationData)
            {
                throw new InvalidOperationException("Attempting to record a creation data on a non-creation data audit!");
            }

            if(creationData == null)
            {
                throw new ArgumentException("Creation data is not provided for audit!");
            }

            //Append created object data to description
            var values = ValueExtracter.ExtractValuesAsString(creationData);
            audit.Description += "\n\n" + values;

            var auditEntity = await RecordActivityAuditAsync(audit);

            return auditEntity;
        }

        public async Task<T> RecordDataForCreationAuditAsyncAndSaveAsync<T, ObjectType>(T audit, ObjectType creationData) where T: AuditBase
        {
            var auditEntity = await RecordDataForCreationAuditAsync<T, ObjectType>(audit, creationData);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordDataForModificationAuditAsync<T, ObjectType>(T audit, ObjectType modificationData) where T: AuditBase
        {
            if (audit.AuditTypeId != (int)AuditTypeEnum.ModificationData)
            {
                throw new InvalidOperationException("Attempting to record a modification data on a non-modification data audit!");
            }

            if(modificationData == null)
            {
                throw new ArgumentException("Modification data is not provided for audit!");
            }

            //Append created object data to description
            var values = ValueExtracter.ExtractValuesAsString(modificationData);
            audit.Description += "\n\n" + values;

            var auditEntity = await RecordActivityAuditAsync(audit);

            return auditEntity;
        }

        public async Task<T> RecordDataForModificationAuditAsyncAndSaveAsync<T, ObjectType>(T audit, ObjectType modificationData) where T: AuditBase
        {
            var auditEntity = await RecordDataForModificationAuditAsync<T, ObjectType>(audit, modificationData);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordModifiedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType oldValue, ObjectType newValue) where T: AuditBase
        {
            var auditEntity = await RecordModifiedActivityAuditAsync<T, ObjectType>(audit, oldValue, newValue);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordDeletedActivityAuditAsync<T, ObjectType>(T audit, ObjectType deletedObject) where T: AuditBase
        {
            if (audit.AuditTypeId != (int)AuditTypeEnum.Delete)
            {
                throw new InvalidOperationException("Attempting to record a deleting activity on a non-deleting audit!");
            }

            if(deletedObject == null)
            {
                throw new ArgumentException("Deleted Object is not provided for audit!");
            }

            //Append deleted object data to description
            var values = ValueExtracter.ExtractValuesAsString(deletedObject);
            audit.Description += "\n\n" + values;

            var auditEntity = await RecordActivityAuditAsync(audit);

            return auditEntity;
        }

        public async Task<T> RecordDeletedActivityAuditAndSaveAsync<T, ObjectType>(T audit, ObjectType deletedObject) where T: AuditBase
        {
            var auditEntity = await RecordDeletedActivityAuditAsync<T, ObjectType>(audit, deletedObject);
            await _context.SaveChangesAsync();

            return auditEntity;
        }

        public async Task<T> RecordNotificationAuditAsync<T>(T audit) where T: NotificationAuditBase
        {
            audit.SetTrackingGuid(_trackingGuid);

            var auditEntity = (await _context.Set<T>().AddAsync(audit)).Entity;
            _logger.LogDebug(audit.Description);

            return auditEntity;
        }

        public async Task<T> RecordNotificationAuditAndSaveAsync<T>(T audit) where T: NotificationAuditBase
        {
            var auditEntity = await RecordNotificationAuditAsync<T>(audit);
            await _context.SaveChangesAsync();

            return auditEntity;
        }
    }
}

