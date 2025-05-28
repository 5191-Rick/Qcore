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

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueStatusAsync(QueueStatusEnum statusEnum, bool throwIfDeleted = true, bool asTracking = false)
        {
            return await RetrieveQueueHelper(statusEnum, null, throwIfDeleted, asTracking);
        }

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueStatusAsync(int id, bool throwIfDeleted = true, bool asTracking = false)
        {
            return await RetrieveQueueHelper(null, id, throwIfDeleted, asTracking);
        }

        protected virtual async Task<QCoreQueueStatus> RetrieveQueueHelper(QueueStatusEnum? statusEnum, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (statusEnum == null && id == null)
            {
                throw new ArgumentNullException(nameof(statusEnum) + " " + nameof(id));
            }


            var queryString = _context.QCoreQueueStatuses.AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var queueStatus = await queryString.SingleOrDefaultAsync(s => s.Id == (int)(statusEnum ?? 0) || s.Id == id);

            if(queueStatus == null)
            {
                var errorMsg = $"Unable to find queue with {(statusEnum.HasValue ? "id of " + (int)statusEnum : "id of " + id )}";
                throw new ArgumentException(errorMsg, statusEnum.HasValue ? nameof(statusEnum) : nameof(id));
            }

            if(throwIfDeleted && queueStatus.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted queueStatus of {(statusEnum.HasValue ? "id of " + (int)statusEnum : "id of " + id )}";
                throw new ArgumentException(errorMsg, statusEnum.HasValue ? nameof(statusEnum) : nameof(id));
            }

            return queueStatus;
        }


    }
}
