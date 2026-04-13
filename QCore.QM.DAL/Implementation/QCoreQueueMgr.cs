using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using Microsoft.IdentityModel.Tokens;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreQueueMgr : IQCoreQueueMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreQueueMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IQCoreQueueStatusMgr _queueStatusMgr;

        public QCoreQueueMgr(QCoreContext context, IQCoreQueueStatusMgr queueStatusMgr, ILogger<QCoreQueueMgr> logger, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _queueStatusMgr = queueStatusMgr;
        }

        public virtual async Task<List<Queue>> GetListAsync()
        {
            return await _context.Queues.ToListAsync();
        }

        public virtual async Task<Queue> GetAsync(Guid guid)
        {
            var queue = await RetrieveQueueAsync(guid);

            return queue;
        }

        public virtual async Task<Queue> GetAsync(long id)
        {
            var queue = await RetrieveQueueAsync(id);

            return queue;
        }

        public virtual async Task<Queue> CreateQueueViaServicePointAsync(Service service, string queueNumber, string remarks, User? user, ServicePoint servicePoint)
        {   
            _logger.LogTrace($"Creating queue for service {service.Name} with queue number {queueNumber} from service point {servicePoint.Name}");

            var now = _clock.Now;
            Queue queue = FormNewQueue(now, service, queueNumber);
            if (!remarks.IsNullOrEmpty())
            {
                queue = AddRemark(queue, now, remarks, user);
            }

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Create, queue, user: user, servicePoint: servicePoint);
            queue.QueueJourneys.Add(queueJourney);

            await _context.Queues.AddAsync(queue);
            await _context.SaveChangesAsync();

            return queue;
        }

        public virtual async Task<Queue> CreateQueueViaKioskAsync(Service service, string queueNumber, string remarks, Kiosk kiosk)
        {   
            _logger.LogTrace($"Creating queue for service {service.Name} with queue number {queueNumber} from kiosk {kiosk.Name}");

            var now = _clock.Now;
            Queue queue = FormNewQueue(now, service, queueNumber);
            if (!remarks.IsNullOrEmpty())
            {
                queue = AddRemark(queue, now, remarks, null);
            }

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Create, queue, kiosk: kiosk);
            queue.QueueJourneys.Add(queueJourney);

            await _context.Queues.AddAsync(queue);
            await _context.SaveChangesAsync();

            return queue;
        }

        public virtual async Task<Queue> CreateQueueViaGreeterAsync(Service service, string queueNumber, string remarks, User user)
        {   
            _logger.LogTrace($"Creating queue for service {service.Name} with queue number {queueNumber} from Greeter");

            var now = _clock.Now;
            Queue queue = FormNewQueue(now, service, queueNumber);
            if (!remarks.IsNullOrEmpty())
            {
                queue = AddRemark(queue, now, remarks, user);
            }

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Create, queue, user: user);
            queue.QueueJourneys.Add(queueJourney);

            await _context.Queues.AddAsync(queue);            
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> CreateQueueViaAppointmentCheckinAsync(Appointment appt, string queueNumber, string remarks)
        {
            _logger.LogTrace($"Creating queue for service {appt.Service.Name} with queue number {queueNumber} from Appointment Check-in");

            var now = _clock.Now;
            Queue queue = FormNewQueue(now, appt.Service, queueNumber, apptId: appt.Id);
            if (!remarks.IsNullOrEmpty())
            {
                queue = AddRemark(queue, now, remarks, null);
            }

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Create, queue);
            queue.QueueJourneys.Add(queueJourney);

            await _context.Queues.AddAsync(queue);            
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> AddQueueRemarksAsync(Queue queue, string newRemarks, User? user)
        {
            var now = _clock.Now;

            AddRemark(queue, now, newRemarks, user);
            queue = _context.Queues.Update(queue).Entity;

            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> EditQueueRemarksAsync(Queue queue, string newRemarks, User? user)
        {
            /*
            queue.Remarks = newRemarks;

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;

            await _context.SaveChangesAsync();
            */

            return queue;
        }

        public async Task<Queue> CallQueueAsync(Queue q, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Calling queue for queue {q.Guid} with queue number {q.QueueNumber}");

            var queue = await RetrieveQueueAsync(q.Id, asTracking: true);

            //Validate that queue has not been ended yet
            if (queue.Status.QueueStatusTypeId == (int)QueueStatusTypeEnum.QueueIsCompleted)
                throw new InvalidOperationException("Calling a completed queue is forbidden");

            var now = _clock.Now;

            queue.StatusId = (int)QueueStatusEnum.Serving;
            queue.ServingTimeUTC = now;
            queue.EndTimeUTC = null; //Reset end time if it exists

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Call, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> EndQueueAsync(Queue queue, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Ending queue for queue {queue.Guid} with queue number {queue.QueueNumber}");

            //Validate that queue has not been ended yet
            if (queue.Status.QueueStatusTypeId == (int)QueueStatusTypeEnum.QueueIsCompleted)
                throw new InvalidOperationException("Ending a completed queue is forbidden");

            var now = _clock.Now;
            queue.StatusId = (int)QueueStatusEnum.Ended;
            queue.ServingTimeUTC = (queue.ServingTimeUTC ?? now); //Set serving time as ending time if it doesn't exist
            queue.EndTimeUTC = now;

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.End, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> MissQueueAsync(Queue queue, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Missing queue for queue {queue.Guid} with queue number {queue.QueueNumber}");

            //Validate that queue has not been ended yet
            if (queue.Status.QueueStatusTypeId == (int)QueueStatusTypeEnum.QueueIsCompleted)
                throw new InvalidOperationException("Missing a completed queue is forbidden");

            var now = _clock.Now;

            queue.StatusId = (int)QueueStatusEnum.Missed;
            queue.EndTimeUTC = now;

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Miss, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> StoreQueueAsync(Queue queue, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Storing queue for queue {queue.Guid} with queue number {queue.QueueNumber}");

            var now = _clock.Now;

            queue.StatusId = (int)QueueStatusEnum.Stored;
            queue.EndTimeUTC = now;

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Store, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> ReactivateQueueAsync(Queue queue, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Reactivating queue for queue {queue.Guid} with queue number {queue.QueueNumber}");

            //Validate that queue is currently stored
            if (queue.StatusId != (int)QueueStatusEnum.Stored && queue.StatusId != (int)QueueStatusEnum.Missed && queue.StatusId != (int)QueueStatusEnum.Ended)
            {
                    throw new InvalidOperationException("Attempting to reactivea a queue that isn't stored");
                }
            var now = _clock.Now;
            queue.StatusId = (int)QueueStatusEnum.Waiting;
            queue.WaitingTimeUTC = now;
            queue.ServingTimeUTC = null; //Reset end time if it exists
            queue.EndTimeUTC = null; //Reset end time if it exists


            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Reactivate, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task<Queue> TransferQueueAsync(Queue queue, Service toService, User? user, ServicePoint servicePoint)
        {
            _logger.LogTrace($"Transferring queue from service {queue.Service.Name} to service {toService.Name}");

            //Validate that it's not transferring to the same service that queue is already in
            if (queue.ServiceId == toService.Id)
                throw new InvalidOperationException("Attempting to transfer to a service that queue is already in");

            var now = _clock.Now;

            queue.ServiceId = toService.Id;
            queue.StatusId = (int)QueueStatusEnum.Waiting;
            queue.WaitingTimeUTC = now; 
            queue.ServingTimeUTC = null; //Reset serving time
            queue.EndTimeUTC = null; //Reset end time if it exists

            var queueJourney = FormQueueJourney(now, QueueJourneyActionEnum.Transfer, queue, user: user, servicePoint: servicePoint);
            await _context.QueueJourneys.AddAsync(queueJourney);

            _context.Entry(queue).State = EntityState.Modified;
            queue = _context.Update(queue).Entity;
            await _context.SaveChangesAsync();

            return queue;
        }

        public async Task ArchiveQueuesAsync()
        {
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var queueList = _context.Queues.Where(q => !q.IsArchived)
                                                .AsTracking()
                                                .ToList();

                var day = _clock.LocalNow;
                foreach (var queue in queueList)
                {
                    var queueCreateTime = _clock.ToLocal(queue.CreateTimeUTC).Value;

                    if(queueCreateTime.Date != day.Date)
                    {
                        var now = _clock.Now;
                        //Archive all queues that do not fall on today
                        queue.ArchivalTimeUTC = now;
                        queue.IsArchived = true;

                        _context.Queues.Update(queue);
                    }
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
        }

        public async Task CleanupQueuesAndServicesAsync()
        {
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                //Clean up queues that are left unserved in service points
                var servicePointList = _context.ServicePoints.Include(sp => sp.ServingQueue)
                                                                .ThenInclude(q => q.Status)
                                                             .Where(sp => !sp.IsDeleted && sp.ServingQueue != null)
                                                             .AsTracking()
                                                             .ToList();
                foreach (var sp in servicePointList)
                {
                    var q = await EndQueueAsync(sp.ServingQueue, null, sp);
                    sp.ServingQueue = null;
                }

                //Reset Queue Numbers in services
                var serviceList = _context.Services.Where(s => !s.IsDeleted)
                                                             .AsTracking()
                                                             .ToList();
                foreach (var service in serviceList)
                {
                    service.GeneratedQueueNumber = null;
                }
                _context.Services.UpdateRange(serviceList);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
        }

        public async Task<List<Queue>> SearchActiveQueues(string queueNumberFilter)
        {
            var queryString = _context.Queues
                                        .Where(q => !q.IsArchived)
                                        .Include(x => x.QueueJourneys)
                                        .Include(x => x.Status)
                                        .Include(x => x.Service)
                                        .Include(x => x.CurrentServicePoint).AsQueryable();

            if (!queueNumberFilter.IsNullOrEmpty())
                queryString = queryString.Where(q => q.QueueNumber.Contains(queueNumberFilter));

            return await queryString.ToListAsync();
        }

        protected virtual async Task<Queue> RetrieveQueueAsync(Guid guid, bool asTracking = false)
        {
            return await RetrieveQueueHelper(guid, null, asTracking);
        }

        protected virtual async Task<Queue> RetrieveQueueAsync(long id, bool asTracking = false)
        {
            return await RetrieveQueueHelper(null, id, asTracking);
        }

        protected virtual async Task<Queue> RetrieveQueueHelper(Guid? guid, long? id, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Queues
                                        .Include(x => x.QueueJourneys)
                                        .Include(x => x.Status)
                                        .Include(x => x.Service)
                                        .Include(x => x.CurrentServicePoint).AsQueryable();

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

        public async Task<int> GetQueuePositionAsync(Queue queue)
        {
            if (queue.StatusId != (int)QueueStatusEnum.Waiting)
            {
                return 0;
            }

            //Find all services with the same service prefix as the current queue
            //Use the queues within as part of the count
            var relevantServices = await _context.Services.Include(s => s.Queues.Where(q => !q.IsArchived &&
                                                                                            q.StatusId == (int)QueueStatusEnum.Waiting &&
                                                                                            q.WaitingTimeUTC < queue.WaitingTimeUTC))
                                                          .Where(s => s.QueuePrefix == queue.Service.QueuePrefix)
                                                          .ToListAsync();

            var queuesAhead = 0;
            foreach(var service in relevantServices)
            {
                queuesAhead += service.Queues.Count();
            }

            return queuesAhead + 1;
        }


        protected virtual Queue FormNewQueue(Instant now, Service service, string queueNumber, long? apptId = null)
        {
            var queue = new Queue
            {
                ServiceId = service.Id,
                QueueNumber = queueNumber,
                CreateTimeUTC = now,
                WaitingTimeUTC = now,
                StatusId = (int)QueueStatusEnum.Waiting,
                AppointmentId = apptId,
            };
            return queue;
        }

        protected virtual Queue AddRemark(Queue queue, Instant now, string remarks, User? user = null)
        {
            var queueRemark = new QueueRemark
            {
                TimestampUTC = now,
                Content = remarks,
                UserId = user?.Id,
                Queue = queue,
            };

            queue.QueueRemarks.Add(queueRemark);

            return queue;
        }


        protected virtual QueueJourney FormQueueJourney(Instant now, QueueJourneyActionEnum actionEnum, Queue queue, User? user = null, ServicePoint? servicePoint = null, Kiosk? kiosk = null)
        {
            var queueJourney = new QueueJourney
            {
                QueueId = queue.Id,
                ServiceId = queue.ServiceId,
                QueueStatusId = queue.StatusId,
                QueueNumber = queue.QueueNumber,
                UserId = user?.Id,
                ServicePointId = servicePoint?.Id, 
                KioskId = kiosk?.Id,
                QueueJourneyActionId = (int)actionEnum,
                TimestampUTC = now,
            };
            return queueJourney;
        }

       

    }
}
