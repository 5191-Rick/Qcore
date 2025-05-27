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

        private readonly IQCoreServiceMgr _serviceMgr;


        public QCoreQueueMgr(QCoreContextBase context, ILogger<QCoreQueueMgr> logger, IMapper mapper, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _clock = clock;
        }

        public virtual async Task<List<QCoreQueue>> GetListAsync()
        {
            return await _context.QCoreQueues.ToListAsync();
        }

        public virtual async Task<QCoreQueue> GetAsync(Guid guid)
        {
            var queue = await RetrieveQueueAsync(guid);

            return queue;
        }

        public virtual async Task<QCoreQueue> GetAsync(int id)
        {
            var queue = await RetrieveQueueAsync(id);

            return queue;
        }

        public virtual async Task<QCoreQueue> CreateQueueAsync(QCoreService service, string queueNumber, QCoreQueue? prevQueue)
        {   
            _logger.LogTrace($"Creating queue for service {service.Name} with queue number {queueNumber}");

            var now = _clock.Now;
            var queue = new QCoreQueue
            {
                ServiceId = service.Id,
                QueueNumber = queueNumber,
                CreateTimeUTC = now,
                StatusId = (int)QueueStatusEnum.Waiting,
                PrevQueueId = prevQueue?.Id
            };

            var entity = await _context.QCoreQueues.AddAsync(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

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
                case QueueStatusEnum.Ended:
                case QueueStatusEnum.Missed:
                case QueueStatusEnum.Transferred:
                case QueueStatusEnum.Stored:
                    queue.ServingTimeUTC = queue.ServingTimeUTC ?? now;
                    queue.EndTimeUTC = now;
                    queue.StatusId = (int)status;
                    return queue;
            }

            throw new NotImplementedException("Unknown status type used");
        }

        public virtual async Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status)
        {
            var changedQueue = ChangeQueueStatus(queue, status);

            _context.QCoreQueues.Update(changedQueue);
            await _context.SaveChangesAsync();

            return changedQueue;
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueAsync(Guid guid)
        {
            return await RetrieveQueueHelper(guid, null);
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueAsync(int id)
        {
            return await RetrieveQueueHelper(null, id);
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueHelper(Guid? guid, int? id)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queue = await _context.QCoreQueues
                                            .Include(x => x.Status)    
                                            .SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);

            if(queue == null)
            {
                var errorMsg = $"Unable to find queue with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            return queue;
        }


        /*
        private Queue? GetNextQueue(IEnumerable<Queue> queues)
        {
            return queues.Where(q => q.StatusId == (int)QueueStatusEnum.Waiting)
                 .OrderBy(q => q.CreateTimeUTC)
                 .FirstOrDefault();
        }
        */

        // CallNextAsync method from CallQueue class
        /*
        public virtual async Task<QCoreQueueDto?> CallNextAsync()
        {
            var nextQueue = await GetNextQueueAsync();

            if (nextQueue == null)
            {
                return null;
            }

            nextQueue = await ChangeQueueStatusAndSaveAsync(nextQueue, QueueStatusEnum.Serving);

            // write to DTO to db
            return _mapper.Map<QCoreQueueDto>(nextQueue);
        }


        public virtual async Task<QCoreQueue?> GenerateNextQueueNumberAndSaveAsync()
        {
            return await _context.QCoreQueues
              .Where(q => q.StatusId == (int)QueueStatusEnum.Waiting)
              .OrderBy(q => q.CreateTimeUTC)
              .FirstOrDefaultAsync();
        }
        */
    }
}
