using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Text.RegularExpressions;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreModuleMgr : IQCoreModuleMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreModuleMgr> _logger;
        private readonly IQCoreAuditMgr _auditMgr;

        public QCoreModuleMgr(QCoreContext context, ILogger<QCoreModuleMgr> logger,
            IQCoreAuditMgr auditMgr)
        {
            _context = context;
            _logger = logger;
            _auditMgr = auditMgr;
        }

        public async Task<List<Module>> GetListAsync()
        {
            return await _context.Modules
                                    .ToListAsync();
        }

        public async Task<Module> GetAsync(ModuleEnum e)
        {
            return await _context.Modules.FirstAsync(m => m.Id == (int)e);
        }

        public async Task<List<Module>> GetAccessibleModulesAsync()
        {
            var accessibleModulesList =  await _context.Modules
                                  .Where(m => m.IsAccessibleInPortal)
                                  .ToListAsync();

            return accessibleModulesList;

        }

        public async Task<List<Module>> GetUserAccessibleModulesAsync(User user)
        {
            var accessibleModulesList =  await _context.Modules
                                  .Where(m => m.IsAccessibleInPortal)
                                  .ToListAsync();

            if (user.IsSuperAdmin)
                return accessibleModulesList;

            return accessibleModulesList.Where(x => user.Modules.Any(m => m.Id == x.Id)).ToList();

        }
    }
}

