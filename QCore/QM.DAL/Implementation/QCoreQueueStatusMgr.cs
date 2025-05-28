using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using QCore.QM.Helper;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NodaTime;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreQueueStatusMgr : IQCoreQueueStatusMgr
    {
        private readonly QCoreContextBase _context;
        private readonly ILogger<QCoreQueueStatusMgr> _logger;

        public QCoreQueueStatusMgr(QCoreContextBase context, ILogger<QCoreQueueStatusMgr> logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual async Task<List<QCoreQueueStatus>> GetListAsync()
        {
            return await _context.QCoreQueueStatuses.ToListAsync();
        }

        public virtual async Task<QCoreQueueStatus> GetAsync(QueueStatusEnum statusEnum)
        {
            var queueStatus = await RetrieveQueueStatusAsync(statusEnum);

            return queueStatus;
        }

        public virtual async Task<QCoreQueueStatus> GetAsync(int id)
        {
            var queue = await RetrieveQueueStatusAsync(id);

            return queue;
        }

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueStatusAsync(QueueStatusEnum statusEnum)
        {
            return await RetrieveQueueHelper(statusEnum, null);
        }

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueStatusAsync(int id)
        {
            return await RetrieveQueueHelper(null, id);
        }

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueHelper(QueueStatusEnum? statusEnum, int? id)
        {
            if (statusEnum == null && id == null)
            {
                throw new ArgumentNullException(nameof(statusEnum) + " " + nameof(id));
            }

            var queueStatus = await _context.QCoreQueueStatuses
                                            .SingleOrDefaultAsync(s => s.Id == (int)(statusEnum ?? 0) || s.Id == id);

            if(queueStatus == null)
            {
                var errorMsg = $"Unable to find queue with {(statusEnum.HasValue ? "id of " + (int)statusEnum : "id of " + id )}";
                throw new ArgumentException(errorMsg, statusEnum.HasValue ? nameof(statusEnum) : nameof(id));
            }

            return queueStatus;
        }


    }
}
