using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Runtime.InteropServices;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreServicePointMgr : IQCoreServicePointMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreServicePointMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueMgr _queueMgr;

        public QCoreServicePointMgr(QCoreContext context, 
                                    ILogger<QCoreServicePointMgr> logger, 
                                    IQCoreServiceMgr serviceMgr, 
                                    IQCoreQueueMgr queueMgr
                                    )
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _queueMgr = queueMgr;
        }

        public virtual async Task<ServicePoint> CreateAsync(QCoreServicePointCreateDto data)
        {
            var serviceList = await _context.Services
                                            .AsTracking() // This is needed so entity won't try to recreate services
                                            .Where(s => data.MappedServicesList.Select(m => m.Guid).Contains(s.Guid) && !s.IsDeleted)
                                            .ToListAsync();

            var newServicePoint = new ServicePoint
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                Services = serviceList,
            };

            newServicePoint.ServicePointServiceMappings = new List<ServicePointServiceMapping>();

            foreach (var service in serviceList)
            {
                newServicePoint.ServicePointServiceMappings.Add(new ServicePointServiceMapping { ServiceId = service.Id, 
                                                                                                ServicePoint = newServicePoint, 
                                                                                                Priority = data.MappedServicesList.First(m => m.Guid == service.Guid).Priority });
            }

            await ValidateServicePointBeforeUpdateInsert(newServicePoint);
            var servicePoint = await _context.ServicePoints.AddAsync(newServicePoint);
            await _context.SaveChangesAsync();

            return servicePoint.Entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid, asTrackable: true);

            servicePoint.IsDeleted = true;

            _context.ServicePoints.Update(servicePoint);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public virtual async Task<ServicePoint> EditAsync(QCoreServicePointEditDto data)
        {
            var servicePoint = await RetrieveServicePointAsync(data.Guid, asTrackable: true);
            servicePoint.Name = data.Name.Trim();

            // Load existing mappings
            await _context.Entry(servicePoint)
                .Collection(sp => sp.ServicePointServiceMappings)
                .LoadAsync();

            var newMappedServiceList = await _context.Services
                                       .AsNoTracking()
                                       .Where(s => data.MappedServicesList.Select(m => m.Guid).Contains(s.Guid) && !s.IsDeleted)
                                       .ToListAsync();

            var newServiceIds = newMappedServiceList.Select(s => s.Id).ToHashSet();

            var mappingsToRemove = servicePoint.ServicePointServiceMappings
                .Where(m => !newServiceIds.Contains(m.ServiceId))
                .ToList();

            foreach (var mapping in mappingsToRemove)
            {
                servicePoint.ServicePointServiceMappings.Remove(mapping);
            }

            // Update mappings
            foreach (var service in newMappedServiceList)
            {
                var priority = data.MappedServicesList.First(m => m.Guid == service.Guid).Priority;
                var existingMapping = servicePoint.ServicePointServiceMappings
                    .FirstOrDefault(m => m.ServiceId == service.Id);

                if (existingMapping != null)
                {
                    existingMapping.Priority = priority;
                }
                else
                {
                    servicePoint.ServicePointServiceMappings.Add(new ServicePointServiceMapping
                    {
                        ServiceId = service.Id,
                        ServicePointId = servicePoint.Id,
                        Priority = priority
                    });
                }
            }

            await ValidateServicePointBeforeUpdateInsert(servicePoint);
            await _context.SaveChangesAsync();
            return servicePoint;
        }

        public virtual async Task<ServicePoint> GetAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            return servicePoint;
        }

        public virtual async Task<ServicePoint> GetAsync(int id)
        {
            var servicePoint = await RetrieveServicePointAsync(id);

            return servicePoint;
        }

        public async Task<List<ServicePoint>> GetListAsync()
        {
            return await _context.ServicePoints
                                            .Include(sp => sp.ServicePointServiceMappings.Where(s => !s.Service.IsDeleted))
                                                .ThenInclude(spsm => spsm.Service)
                                            .Include(sp => sp.Services.Where(s => !s.IsDeleted))
                                            .Where(sp => !sp.IsDeleted)
                                            .ToListAsync();
        }

        public virtual async Task<List<Queue>> GetQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var servingQueue = await GetServingQueueAsync(servicePoint);

            //Add currently serving queue if it exists
            if (servingQueue != null)
            {
                queueList.Insert(0, servingQueue);
            }

            return queueList;
        }

        public virtual async Task<List<Queue>> GetStoredQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedStoredQueueList(servicePoint);

            return queueList;
        }

        public virtual async Task<List<Queue>> GetMissQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedMissQueueList(servicePoint);

            return queueList;
        }

        public virtual async Task<List<Queue>> GetEndedQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedEndedQueueList(servicePoint);
            return queueList;
        }
        public virtual async Task<List<Service>> GetServiceList(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            return servicePoint.Services.ToList();
        }

        public virtual async Task<Queue?> CallNextQueueAsync(Guid guid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            var queueList = await GetSortedWaitingQueueList(servicePoint);
            var nextQueue = queueList.FirstOrDefault();

            if(nextQueue == null)
                return null;

            try
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    //End any queue currently being served
                    var endedQueue = await EndServingQueuesAsync(user, servicePoint);

                    if(endedQueue != null)
                        _context.Update(endedQueue);

                    nextQueue = await _queueMgr.CallQueueAsync(nextQueue, user, servicePoint);

                    AttachServingQueue(ref servicePoint, nextQueue);

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
            }
            catch (DbUpdateException db)
            {
                throw new DbUpdateException("There was a conflict when attempting to call queue. Please try again.");
            }
            catch (Exception)
            {
                throw;
            }

            return await RetrieveQueueContentsFromContextAsync(nextQueue);
        }

        public virtual async Task<Queue> CallQueueAsync(Guid guid, Guid queueGuid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid, asTrackable: true);
            var queueToCall = await _queueMgr.GetAsync(queueGuid);

            try
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    //End any queue currently being served (Unless it's the same queue being called)
                    Queue? endedQueue = null;

                    if (servicePoint?.ServingQueue?.Guid != queueGuid)
                        endedQueue = await EndServingQueuesAsync(user, servicePoint);

                    if (endedQueue != null)
                        _context.Update(endedQueue);

                    queueToCall = await _queueMgr.CallQueueAsync(queueToCall, user, servicePoint);

                    AttachServingQueue(ref servicePoint, queueToCall);

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
            }
            catch (DbUpdateException db)
            {
                throw new DbUpdateException("There was a conflict when attempting to call queue. Please try again.");
            }
            catch (Exception)
            {
                throw;
            }

            return await RetrieveQueueContentsFromContextAsync(queueToCall);
        }

        public virtual async Task<Queue> MissQueueAsync(Guid guid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to miss a queue when it's not serving any queue");
            }

            queue = await _queueMgr.MissQueueAsync(queue, user, servicePoint);

            DetachServingQueueAsync(ref servicePoint);

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public virtual async Task<Queue> StoreQueueAsync(Guid guid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            queue = await _queueMgr.StoreQueueAsync(queue, user, servicePoint);

            DetachServingQueueAsync(ref servicePoint);

            var entity = _context.Queues.Update(queue);
            await _context.SaveChangesAsync();

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public virtual async Task<Queue> ReactivateQueueAsync(Guid guid, Guid queueGuid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queue = await _queueMgr.GetAsync(queueGuid);

            if (queue.StatusId != (int)QueueStatusEnum.Stored && queue.StatusId != (int)QueueStatusEnum.Missed && queue.StatusId != (int)QueueStatusEnum.Ended)
            {
                throw new ArgumentException($"Attempting to reactivate a queue that's not stored", nameof(queueGuid));
            }

            var reactivatedQueue = await _queueMgr.ReactivateQueueAsync(queue, user, servicePoint);

            return await RetrieveQueueContentsFromContextAsync(reactivatedQueue);
        }
        public async Task<Queue> ReactivateAndCallQueueAsync(Guid guid, Guid queueGuid, User user)
        {
            _logger.LogTrace($"Reactivating and calling queue {queueGuid} with queue number {queueGuid}");

            var reactivatedQueue = await ReactivateQueueAsync(guid, queueGuid, user);

            return await CallQueueAsync(guid, queueGuid, user);
        }

        public virtual async Task<Queue> EndQueueAsync(Guid guid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to end a queue when it's not serving any queue");
            }

            queue = await _queueMgr.EndQueueAsync(queue, user, servicePoint);

            DetachServingQueueAsync(ref servicePoint);

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public virtual async Task<Queue> TransferQueueAsync(Guid guid, Guid serviceGuid, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var newService = await _serviceMgr.GetAsync(serviceGuid);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            queue = await _queueMgr.TransferQueueAsync(queue, newService, user, servicePoint);

            DetachServingQueueAsync(ref servicePoint);

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public virtual async Task<Queue?> CreateQueueAsync(Guid guid, Guid serviceGuid, string remarks, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var service = await _serviceMgr.GetAsync(serviceGuid);

            _logger.LogTrace($"Service point {servicePoint.Name} is called to create a queue of service {service.Name}");

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);

            var queue = await _queueMgr.CreateQueueViaServicePointAsync(service, nextQueueNum, remarks, user, servicePoint);

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public async Task<Queue?> EditQueueRemarksAsync(Guid guid, Guid queueGuid, string remarks, User user)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queue = await _queueMgr.GetAsync(queueGuid);

            var editedQueue = await _queueMgr.EditQueueRemarksAsync(queue, remarks, user);

            return editedQueue;
        }


        protected virtual async Task ValidateServicePointBeforeUpdateInsert(ServicePoint servicePoint)
        {
            if(servicePoint.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service point of {servicePoint.Guid}!";
                throw new ArgumentException(errorMsg, nameof(servicePoint));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.Services.AnyAsync(s => s.Name == servicePoint.Name && 
                                                                                s.Guid != servicePoint.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for service point: {servicePoint.Name}!";
                throw new ArgumentException(errorMsg, nameof(servicePoint));
            }
        }

        protected virtual async Task<List<Queue>> GetSortedWaitingQueueList(ServicePoint servicePoint)
        {
            //Sort queues by priority, followed by creation time
            SortedSet<Tuple<int, Queue>> priorityQueueSet = new SortedSet<Tuple<int, Queue>>(
                Comparer<Tuple<int, Queue>>.Create(
                    (lhs, rhs) =>
                    {
                        var priority1 = lhs.Item1; 
                        var priority2 = rhs.Item1;

                        if(priority1 != priority2)
                            return priority1.CompareTo(priority2);

                        var createTime1 = lhs.Item2.CreateTimeUTC; 
                        var createTime2 = rhs.Item2.CreateTimeUTC;

                        return createTime1.CompareTo(createTime2);
                    }
                )
            );

            //Retrieve queues from DB
            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();
            foreach(var service in servicePoint.Services)
            {
                await _context.Entry(service).Collection(sp => sp.Queues).LoadAsync();

                _context.Entry(service).State = EntityState.Detached;
            }

            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                var servicePriority = servicePoint.ServicePointServiceMappings.First(ssm => ssm.ServiceId == service.Id).Priority;

                //Combine all relevant queues under mapped services, along with the relevant priority
                priorityQueueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Waiting).Select(e => new Tuple<int, Queue>(servicePriority,e)));
            }

            //Load data that should appear
            foreach (var tuple in priorityQueueSet)
            {
                var queue = tuple.Item2;

                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();

                _context.Entry(queue).State = EntityState.Detached;
            }

            return priorityQueueSet.Select(t => t.Item2).ToList();
        }

        protected virtual async Task<List<Queue>> GetSortedStoredQueueList(ServicePoint servicePoint)
        {
            //Sort queues by creation time
            SortedSet<Queue> queueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => lhs.CreateTimeUTC.CompareTo(rhs.CreateTimeUTC)
                )
            );

            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();
            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                await _context.Entry(service).Collection(s => s.Queues).LoadAsync();

                queueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Stored));
            }

            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.ToList();
        }


        public virtual async Task<Queue?> GetServingQueueAsync(ServicePoint servicePoint)
        {
            await _context.Entry(servicePoint).Reference(q => q.ServingQueue).LoadAsync();

            if(servicePoint.ServingQueue is not null)
            {
                await _context.Entry(servicePoint.ServingQueue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(servicePoint.ServingQueue).Reference(q => q.Status).LoadAsync();
            }

            return servicePoint.ServingQueue;
        }

        protected virtual async Task<Queue?> EndServingQueuesAsync(User user, ServicePoint servicePoint)
        {
            var servingQueue = await GetServingQueueAsync(servicePoint);
            if (servingQueue != null)
            {
                servingQueue = await _queueMgr.EndQueueAsync(servingQueue, user, servicePoint);

            }
            DetachServingQueueAsync(ref servicePoint);

            return servingQueue;
        }

        protected virtual async Task<ServicePoint> RetrieveServicePointAsync(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveServicePointHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<ServicePoint> RetrieveServicePointAsync(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveServicePointHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<ServicePoint> RetrieveServicePointHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            var queryString = _context.ServicePoints
                                                    .Include(sp => sp.ServingQueue)
                                                              .ThenInclude(s => s.Status)
                                                        .Include(sp => sp.ServingQueue)
                                                              .ThenInclude(s => s.Service)
                                                    .Include(sp => sp.Services.Where(s => !s.IsDeleted))
                                                    .Include(sp => sp.ServicePointServiceMappings.Where(e => !e.Service.IsDeleted))
                                                              .ThenInclude(spsm => spsm.Service)
                                                                  .ThenInclude(s => s.Queues)
                                                     .AsSplitQuery()
                                                     .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();
            else
                queryString = queryString.AsNoTracking();

            var servicePoint = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);

            if(servicePoint == null)
            {
                var errorMsg = $"Unable to find service point with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if (throwIfDeleted && servicePoint.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service point of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return servicePoint;
        }

        protected virtual ServicePoint AttachServingQueue(ref ServicePoint sp, Queue queue)
        {
            if(sp.ServingQueue != null && sp.ServingQueue.Guid != queue.Guid)
            {
                throw new InvalidOperationException("Attempting to attach serving queue to a service point that is still serving a queue!");
            }

            sp.ServingQueue = queue;
            _context.Entry(sp).State = EntityState.Modified;

            _context.ServicePoints.Update(sp);
            _context.SaveChanges();

            return sp;
        }

        protected virtual ServicePoint DetachServingQueueAsync(ref ServicePoint sp)
        {
            if(sp.ServingQueue != null)
            {
                _context.Entry(sp).State = EntityState.Modified;
                sp.ServingQueue = null;
                _context.ServicePoints.Update(sp);
                _context.SaveChanges();
            }

            return sp;
        }

        protected virtual async Task<Queue> RetrieveQueueContentsFromContextAsync(Queue queue) 
        {
            var refreshedQueue = await _queueMgr.GetAsync(queue.Id);
            await _context.Entry(refreshedQueue).Reference(q => q.Status).LoadAsync();
            await _context.Entry(refreshedQueue).Reference(q => q.Service).LoadAsync();
            await _context.Entry(refreshedQueue.Service).Collection(s => s.Queues).LoadAsync();
            await _context.Entry(refreshedQueue).Reference(q => q.CurrentServicePoint).LoadAsync();

            return refreshedQueue;
        }

        protected virtual async Task<List<Queue>> GetSortedMissQueueList(ServicePoint servicePoint)
        {
           
            SortedSet<Queue> queueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => lhs.CreateTimeUTC.CompareTo(rhs.CreateTimeUTC)
                )
            );

            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();
            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                await _context.Entry(service).Collection(s => s.Queues).LoadAsync();

                queueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Missed));
            }

            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.ToList();
        }

        protected virtual async Task<List<Queue>> GetSortedEndedQueueList(ServicePoint servicePoint)
        {
            //Sort queues by creation time
            SortedSet<Queue> queueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => lhs.CreateTimeUTC.CompareTo(rhs.CreateTimeUTC)
                )
            );

            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();
            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                await _context.Entry(service).Collection(s => s.Queues).LoadAsync();

                queueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Ended));
            }

            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.ToList();
        }

    }
}
