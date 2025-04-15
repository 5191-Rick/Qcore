using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using System.Reflection;
using System.Threading.Tasks;
using System.Collections.Generic;
using QCore.QM.DAL.Interface;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreEngine : IQCoreEngine
    {
        private readonly QcoreContext _context;
        private readonly ILogger<QCoreEngine> _logger;


        public QCoreEngine(QcoreContext context, ILogger<QCoreEngine> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<QCore.QM.Database.Queue>> GetQueues()
        {
            _logger.LogTrace("Getting queues...");

            var list = await _context.Queues.ToListAsync();

            _logger.LogTrace("Done with getting queues...");

            return list;
        }
    }
}
