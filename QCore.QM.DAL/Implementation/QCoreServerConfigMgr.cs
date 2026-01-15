using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NodaTime;
using QCore.QM.Common;
using Microsoft.IdentityModel.Tokens;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreServerConfigMgr : IQCoreServerConfigMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreServerConfigMgr> _logger;

        public QCoreServerConfigMgr(QCoreContext context, ILogger<QCoreServerConfigMgr> logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual async Task<List<ServerConfig>> GetListAsync()
        {
            return await _context.ServerConfigs.ToListAsync();
        }

        public virtual async Task<ServerConfig> GetAsync(ServerConfigEnum configEnum)
        {
            var config = await RetrieveServerConfigAsync(configEnum);

            return config;
        }

        public virtual async Task<ServerConfig> GetAsync(int id)
        {
            var config = await RetrieveServerConfigAsync(id);

            return config;
        }

        public async Task<ServerConfig> EditAsync(ServerConfig data)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var config = await RetrieveServerConfigAsync(data.Id, asTracking:true);

                config.Name = data.Name.Trim();
                config.Description = data.Description.Trim();
                config.Value = data.Value;

                //Validate values
                await ValidateServerConfigBeforeUpdate(config);

                _context.ServerConfigs.Update(config);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return config;
            }
        }

        public async Task<TimeOnly> GetArchivingTimeAsync()
        {
            var timeStr = (await GetAsync(ServerConfigEnum.ArchivingTime)).Value;
            TimeOnly time = new TimeOnly();

            if(!TimeOnly.TryParse(timeStr, out time))
            {
                var errorMsg = $"Unable to parse Archiving Time: {timeStr}!";
                throw new InvalidOperationException(errorMsg);
            }

            return time;
        }

        public async Task<TimeOnly> GetCleanupQueuesAndServicesTime()
        {
            var timeStr = (await GetAsync(ServerConfigEnum.EndOutstandingQueuesTime)).Value;
            TimeOnly time = new TimeOnly();

            if(!TimeOnly.TryParse(timeStr, out time))
            {
                var errorMsg = $"Unable to parse End Outstanding Queues Time: {timeStr}!";
                throw new InvalidOperationException(errorMsg);
            }

            return time;
        }

        protected virtual async Task ValidateServerConfigBeforeUpdate(ServerConfig serverConfig)
        {
            //Try to find duplicate names in the system
            bool serverConfigExists = await _context.ServerConfigs.AnyAsync(s => s.Id == serverConfig.Id);

            if (!serverConfigExists)
            {
                var errorMsg = $"Server Config {serverConfig.Id}:{serverConfig.Name} does not exists in database!";
                throw new ArgumentException(errorMsg, nameof(serverConfig));
            }

            //Ensure the values are valid
            if(serverConfig.Name.Trim().IsNullOrEmpty())
            {
                var errorMsg = $"Server Config Name cannot be null or empty";
                throw new ArgumentException(errorMsg);
            }
        }

        protected virtual async Task<ServerConfig> RetrieveServerConfigAsync(ServerConfigEnum configEnum, bool asTracking = false)
        {
            return await RetrieveConfigHelper(configEnum, null, asTracking);
        }

        protected virtual async Task<ServerConfig> RetrieveServerConfigAsync(int id, bool asTracking = false)
        {
            return await RetrieveConfigHelper(null, id, asTracking);
        }

        protected virtual async Task<ServerConfig> RetrieveConfigHelper(ServerConfigEnum? configEnum, int? id, bool asTracking = false)
        {
            if (configEnum == null && id == null)
            {
                throw new ArgumentNullException(nameof(configEnum) + " " + nameof(id));
            }


            var queryString = _context.ServerConfigs.AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var serverConfig = await queryString.SingleOrDefaultAsync(s => s.Id == (int)(configEnum ?? 0) || s.Id == id);

            if(serverConfig == null)
            {
                var errorMsg = $"Unable to find queue with {(configEnum.HasValue ? "id of " + (int)configEnum : "id of " + id )}";
                throw new ArgumentException(errorMsg, configEnum.HasValue ? nameof(configEnum) : nameof(id));
            }

            return serverConfig;
        }

    }
}
