using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QCore.Database;
using QCore.Interface;
using System.Reflection;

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

        public bool Init(IServiceCollection service, IConfiguration Configuration)
        {
            _logger.LogInformation("Initing QCore...")

            service.AddDbContext<QcoreContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("QCore")));

            _logger.LogInformation("QCore done initializing");
            return true;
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
