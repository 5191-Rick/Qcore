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
    public class QCoreQueueMgrSimple : IQCoreQueueMgr
    {
        private readonly QCoreContextBase _context;
        private readonly IMapper _mapper;
        private readonly ILogger<QCoreQueueMgrSimple> _logger;
        private readonly INodaClock _clock;

        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueStatusMgr _queueStatusMgr;


        public QCoreQueueMgrSimple(QCoreContextBase context, ILogger<QCoreQueueMgrSimple> logger, IMapper mapper, INodaClock clock, IQCoreQueueStatusMgr queueStatusMgr)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _clock = clock;
            _queueStatusMgr = queueStatusMgr;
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

        public virtual async Task<QCoreQueue> GetAsync(long id)
        {
            var queue = await RetrieveQueueAsync(id);

            return queue;
        }

        public virtual async Task<QCoreQueue> CreateQueueAsync(QCoreService service, string queueNumber, QCoreQueue? prevQueue)
        {   
            _logger.LogTrace($"Creating queue for service {service.Name} with queue number {queueNumber}");

            //var startingStatus = await _queueStatusMgr.GetAsync(QueueStatusEnum.Waiting);

            var now = _clock.Now;
            var queue = new QCoreQueue
            {
                ServiceId = service.Id,
                QueueNumber = queueNumber,
                CreateTimeUTC = now,
                StatusId = (int)QueueStatusEnum.Waiting,
                PrevQueueId = prevQueue?.Id
            };

            await _context.QCoreQueues.AddAsync(queue);
            await _context.SaveChangesAsync();

            return queue;
        }

        public virtual async Task<QCoreQueue> ChangeQueueStatusAsync(QCoreQueue queue, QueueStatusEnum status)
        {
            var now = _clock.Now;

            var queueEntity = _context.Attach(queue).Entity;

            switch (status)
            {
                case QueueStatusEnum.Waiting:
                    throw new InvalidOperationException("Should not change to a starting queue status");
                case QueueStatusEnum.Serving:
                    queueEntity.ServingTimeUTC = now;
                    queueEntity.StatusId = (int)status;
                    break;
                case QueueStatusEnum.Ended:
                case QueueStatusEnum.Missed:
                case QueueStatusEnum.Transferred:
                case QueueStatusEnum.Stored:
                    queueEntity.ServingTimeUTC = queueEntity.ServingTimeUTC ?? now;
                    queueEntity.EndTimeUTC = now;
                    queueEntity.StatusId = (int)status;
                    break;
                default:
                    throw new NotImplementedException("Unknown status type used");
            }

            //Detach entity
            _context.Entry(queueEntity).State = EntityState.Detached;

            return queueEntity;
        }

        public virtual async Task<QCoreQueue> ChangeQueueStatusAndSaveAsync(QCoreQueue queue, QueueStatusEnum status)
        {
            var changedQueue = await ChangeQueueStatusAsync(queue, status);

            _context.QCoreQueues.Update(changedQueue);
            await _context.SaveChangesAsync();

            return changedQueue;
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueAsync(Guid guid, bool asTracking = false)
        {
            return await RetrieveQueueHelper(guid, null, asTracking);
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueAsync(long id, bool asTracking = false)
        {
            return await RetrieveQueueHelper(null, id, asTracking);
        }

        protected virtual async Task<QCoreQueue> RetrieveQueueHelper(Guid? guid, long? id, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.QCoreQueues.Include(x => x.Status).AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var queue = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);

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
