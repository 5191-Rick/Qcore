using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QCore.Database;
using QCore.Interface;
using System.Reflection;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace QCore.Implementation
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

        public async Task<List<QCore.Database.Queue>> GetQueues()
        {
            _logger.LogTrace("Getting queues...");

            var list = await _context.Queues.ToListAsync();

            _logger.LogTrace("Done with getting queues...");

            return list;
        }
    }
}
