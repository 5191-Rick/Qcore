using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.Common;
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
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IConfiguration _configuration;

        private readonly int _queueNumToRetrieve = 50;
        private readonly int _missedQueueNumToRetrieve = 30;
        private int _maxVideoFilesToKeep = 10;

        public QCoreAuditMgr(QCoreContext context, ILogger<QCoreAuditMgr> logger,
            IQCoreServicePointMgr servicePointMgr, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _servicePointMgr = servicePointMgr;
            _configuration = configuration;
        }

        public async Task<AuditDto> RecordActivityAudit(string description, WebActivityTypeEnum webActivityTypeEnum, ModuleEnum moduleEnum)
        {
            throw new NotImplementedException();
        }

        public async Task<AuditDto> RecordCreatedActivityAudit<T>(string descriptionPrefix, ModuleEnum moduleEnum, T? value)
        {
            throw new NotImplementedException();
        }

        public async Task<AuditDto> RecordLoginActivityAudit(int accountId)
        {
            throw new NotImplementedException();
        }

        public async Task<AuditDto> RecordModifiedActivityAudit<T>(string descriptionPrefix, ModuleEnum moduleEnum, T? oldValue, T? newValue)
        {
            throw new NotImplementedException();
        }
    }
}

