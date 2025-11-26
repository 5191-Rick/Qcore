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
        private readonly IConfiguration _configuration;

        public QCoreAuditMgr(QCoreContext context, 
            ILogger<QCoreAuditMgr> logger,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<T> RecordActivityAuditAsync<T>(T audit) where T: AuditBase
        {
            var auditEntity = (await _context.Set<T>().AddAsync(audit)).Entity;

            return auditEntity;
        }

        public async Task<T> RecordActivityAuditAndSaveAsync<T>(T audit) where T: AuditBase
        {
            var auditEntity = await RecordActivityAuditAsync<T>(audit);
            await _context.SaveChangesAsync();

            return auditEntity;
        }
    }
}

