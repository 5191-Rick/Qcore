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
    public class QCoreQueueMgr : IQCoreQueueMgr
    {
        private readonly QCoreContextBase _context;
        private readonly IMapper _mapper;
        private readonly ILogger<QCoreQueueMgr> _logger;
        private readonly INodaClock _clock;


        public QCoreQueueMgr(QCoreContextBase context, ILogger<QCoreQueueMgr> logger, IMapper mapper, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _clock = clock;
        }

        /*
        private Queue? GetNextQueue(IEnumerable<Queue> queues)
        {
            return queues.Where(q => q.StatusId == (int)QueueStatusEnum.Waiting)
                 .OrderBy(q => q.CreateTimeUTC)
                 .FirstOrDefault();
        }
        */

        public virtual QCoreQueue ChangeQueueStatus(QCoreQueue queue, QueueStatusEnum status)
        {
            var now = _clock.Now;

            switch (status)
            {
                case QueueStatusEnum.Waiting:
                    throw new InvalidOperationException("Should not change to a starting queue status");
                case QueueStatusEnum.Serving:
                    queue.ServingTimeUTC = now;
                    queue.StatusId = (int)status;
                    return queue;
                case QueueStatusEnum.Completed:
                    queue.ServingTimeUTC = queue.ServingTimeUTC ?? now;
                    queue.EndTimeUTC = now;
                    queue.StatusId = (int)status;
                    return queue;
            }

            throw new NotImplementedException("Unknown status type used");
        }

        public virtual async Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status)
        {
            ChangeQueueStatus(queue, status);

            _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            return queue;
        }

        // CallNextAsync method from CallQueue class
        public virtual async Task<QCoreQueueDto?> CallNextAsync()
        {
            /*
            var queues = _context.Queues.ToList();

            var nextQueue = GetNextQueue(queues);
            */
            var nextQueue = await GetNextQueueAsync();

            if (nextQueue == null)
            {
                return null;
            }

            nextQueue = await ChangeQueueStatusAndSaveAsync(nextQueue, QueueStatusEnum.Serving);

            // write to DTO to db
            return _mapper.Map<QCoreQueueDto>(nextQueue);
        }


        public virtual async Task<QCoreQueue?> GetNextQueueAsync()
        {
            return await _context.QCoreQueues
              .Where(q => q.StatusId == (int)QueueStatusEnum.Waiting)
              .OrderBy(q => q.CreateTimeUTC)
              .FirstOrDefaultAsync();
        }

        public virtual async Task<QCoreQueueDto> AddQueue()
        {   
            var defaultStatus = await GetDefaultStatus("Waiting");
            _logger.LogDebug("defaultStatus is null? " + (defaultStatus == null));

            var queue = NewBasicQueue(defaultStatus!.Id);

            await _context.QCoreQueues.AddAsync(queue);
            await _context.SaveChangesAsync();

            return _mapper.Map<QCoreQueueDto>(queue);
        }


        public async Task<List<QCoreQueueDto>>GetQueues() //this is a read function 
        {
            _logger.LogTrace("Getting queues...");

            var list = await _context.QCoreQueues
                                    .Include(x => x.Status) /// public virtual
                                    .ToListAsync();

            _logger.LogTrace("Done with getting queues...");

            var mappedList = _mapper.Map<List<QCoreQueueDto>>(list);

            return mappedList;
        }

        // Extracted method for unit testing
        protected virtual QCore.QM.Database.QCoreQueue NewBasicQueue(int statusId)
        {
            var now = _clock.Now;
            var queueNumber = GenerateQueueNumber(now);

            return new QCore.QM.Database.QCoreQueue
            {
                QueueNumber = queueNumber,
                CreateTimeUTC = now,
                StatusId = statusId
            };
        }

        protected virtual string GenerateQueueNumber(Instant now)
        {
            return $"Q{now.ToDateTimeUtc():yyyyMMddHHmmss}";
        }

        // Helper method to get default status from the database
        private async Task<QCoreQueueStatus?> GetDefaultStatus(string statusName)
        {
            return await _context.QCoreQueueStatuses.FirstOrDefaultAsync(s => s.Name == statusName);
        }
    }
}
