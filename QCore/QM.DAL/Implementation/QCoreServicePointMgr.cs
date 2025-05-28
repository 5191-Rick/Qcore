using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.Helper;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace QCore.QM.DAL.Implementation
{
    internal class QCoreServicePointMgr : IQCoreServicePointMgr
    {
        private readonly QCoreContextBase _context;
        private readonly ILogger<QCoreServicePointMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueMgr _queueMgr;

        public QCoreServicePointMgr(QCoreContextBase context, 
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

        public virtual async Task<QCoreServicePoint> CreateAsync(QCoreServicePointCreateDto data)
        {
            var serviceList = await _context.QCoreServices
                                            .AsTracking() // This is needed so entity won't try to recreate services
                                            .Where(s => data.MappedServicesList.Contains(s.Guid))
                                            .ToListAsync();

            var newServicePoint = new QCoreServicePoint
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                Services = serviceList,
            };

            await ValidateServicePointBeforeUpdateInsert(newServicePoint);
            var service = await _context.QCoreServicePoints.AddAsync(newServicePoint);
            await _context.SaveChangesAsync();

            return service.Entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid, asTrackable: true);

            servicePoint.IsDeleted = true;

            _context.QCoreServicePoints.Update(servicePoint);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public virtual async Task<QCoreServicePoint> EditAsync(QCoreServicePointEditDto data)
        {
            //Use locks to prevent concurrency issues with generated queue number
            var servicePoint = await RetrieveServicePointAsync(data.Guid, asTrackable: true);

            servicePoint.Name = data.Name.Trim();

            var newMappedServiceList = await _context.QCoreServices
                                       .AsTracking()
                                       .Where(s => data.MappedServicesList.Contains(s.Guid))
                                       .ToListAsync();
            if(servicePoint.Services != newMappedServiceList)
            {
                servicePoint.Services = newMappedServiceList;
            }

            //Validate values
            await ValidateServicePointBeforeUpdateInsert(servicePoint);

            _context.QCoreServicePoints.Update(servicePoint);
            await _context.SaveChangesAsync();

            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();

            return servicePoint;
        }

        public virtual async Task<QCoreServicePoint> GetAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            return servicePoint;
        }

        public virtual async Task<QCoreServicePoint> GetAsync(int id)
        {
            var servicePoint = await RetrieveServicePointAsync(id);

            return servicePoint;
        }

        public async Task<List<QCoreServicePoint>> GetListAsync()
        {
            return await _context.QCoreServicePoints
                                            .Include(s => s.Services)
                                            .Where(s => !s.IsDeleted)
                                            .ToListAsync();
        }

        public virtual async Task<List<QCoreQueue>> GetQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var servingQueue = await GetServingQueuesAsync(servicePoint);

            //Add currently serving queue if it exists
            if (servingQueue != null)
            {
                queueList.Insert(0, servingQueue);
            }

            return queueList;
        }

        public virtual async Task<List<QCoreQueue>> GetStoredQueueListAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedStoredQueueList(servicePoint);

            return queueList;
        }

        public virtual async Task<List<QCoreService>> GetServiceList(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            return servicePoint.Services.ToList();
        }

        public virtual async Task<QCoreQueue?> CallNextQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            var queueList = await GetSortedWaitingQueueList(servicePoint);
            var nextQueue = queueList.FirstOrDefault();

            if(nextQueue == null)
                return null;

            using (var transaction = _context.Database.BeginTransaction())
            {
                //End any queue currently being served
                var endedQueue = await EndServingQueuesAsync(servicePoint);

                if(endedQueue != null)
                    _context.Update(endedQueue);

                var queueToCall = await _queueMgr.GetAsync(nextQueue.Id); //Need to retrieve queue again instead of using
                                                                          //nextQueue as something tracked by that variable causes issues

                queueToCall.ServicePointId = servicePoint.Id;
                queueToCall = await _queueMgr.ChangeQueueStatusAsync(queueToCall, QueueStatusEnum.Serving);
                _context.Update(queueToCall);

                var count = await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _context.Entry(queueToCall).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queueToCall).Reference(q => q.Status).LoadAsync();
                await _context.Entry(queueToCall).Reference(q => q.ServicePoint).LoadAsync();

                return queueToCall;
            }
        }

        public virtual async Task<QCoreQueue> CallQueueAsync(Guid guid, Guid queueGuid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);

            using (var transaction = _context.Database.BeginTransaction())
            {
                //End any queue currently being served
                var endedQueue = await EndServingQueuesAsync(servicePoint);

                if(endedQueue != null)
                    _context.Update(endedQueue);

                var queueToCall = await _queueMgr.GetAsync(queueGuid);

                queueToCall.ServicePointId = servicePoint.Id;
                queueToCall = await _queueMgr.ChangeQueueStatusAsync(queueToCall, QueueStatusEnum.Serving);
                _context.Update(queueToCall);

                var count = await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _context.Entry(queueToCall).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queueToCall).Reference(q => q.Status).LoadAsync();
                await _context.Entry(queueToCall).Reference(q => q.ServicePoint).LoadAsync();

                return queueToCall;
            }
        }

        public virtual async Task<QCoreQueue> MissQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueuesAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to miss a queue when it's not serving any queue");
            }

            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Missed);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            await entity.Reference(q => q.Service).LoadAsync();
            await entity.Reference(q => q.Status).LoadAsync();
            await entity.Reference(q => q.ServicePoint).LoadAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreQueue> StoreQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueuesAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Stored);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            await entity.Reference(q => q.Service).LoadAsync();
            await entity.Reference(q => q.Status).LoadAsync();
            await entity.Reference(q => q.ServicePoint).LoadAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreQueue> ReactivateQueueAsync(Guid guid, Guid queueGuid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queue = await _queueMgr.GetAsync(queueGuid);

            if (queue.StatusId != (int)QueueStatusEnum.Stored)
            {
                throw new ArgumentException($"Attempting to reactivate a queue that's not stored", nameof(queueGuid));
            }

            var reactivatedQueueExists = _context.QCoreQueues.Any(q => q.PrevQueueId == queue.Id);
            if (reactivatedQueueExists)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to reactivate a queue when it has already been reactivated!");
            }

            var service = await _serviceMgr.GetAsync(queue.ServiceId);
            var reactivatedQueue = await _queueMgr.CreateQueueAsync(service, queue.QueueNumber, queue);

            await _context.Entry(reactivatedQueue).Reference(q => q.Service).LoadAsync();
            await _context.Entry(reactivatedQueue).Reference(q => q.Status).LoadAsync();
            await _context.Entry(reactivatedQueue).Reference(q => q.ServicePoint).LoadAsync();

            return reactivatedQueue;
        }

        public virtual async Task<QCoreQueue> EndQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueuesAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to end a queue when it's not serving any queue");
            }

            await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Ended);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            await entity.Reference(q => q.Service).LoadAsync();
            await entity.Reference(q => q.Status).LoadAsync();
            await entity.Reference(q => q.ServicePoint).LoadAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreQueue> TransferQueueAsync(Guid guid, Guid serviceGuid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);
            var newService = await _serviceMgr.GetAsync(serviceGuid);

            var queue = await GetServingQueuesAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                await _queueMgr.ChangeQueueStatusAsync(queue, QueueStatusEnum.Transferred);

                _context.QCoreQueues.Update(queue);

                //Create new transferred queue
                var newQueue = await _queueMgr.CreateQueueAsync(newService, queue.QueueNumber, queue);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                await _context.Entry(newQueue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(newQueue).Reference(q => q.Status).LoadAsync();
                await _context.Entry(newQueue).Reference(q => q.ServicePoint).LoadAsync();

                return newQueue;
            }
        }

        public virtual async Task<QCoreQueue?> CreateQueueAsync(Guid guid, Guid serviceGuid)
        {

            var servicePoint = await RetrieveServicePointAsync(guid);
            var service = await _serviceMgr.GetAsync(serviceGuid);

            _logger.LogTrace($"Service point {servicePoint.Name} is called to create a queue of service {service.Name}");

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);

            var queue = await _queueMgr.CreateQueueAsync(service, nextQueueNum);

            await _context.SaveChangesAsync();

            _context.Entry(queue).Reference(q => q.Status).Load();
            _context.Entry(queue).Reference(q => q.Service).Load();
            _context.Entry(queue).Reference(q => q.ServicePoint).Load();

            return queue;
        }


        protected virtual async Task ValidateServicePointBeforeUpdateInsert(QCoreServicePoint servicePoint)
        {
            if(servicePoint.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service point of {servicePoint.Guid}!";
                throw new ArgumentException(errorMsg, nameof(servicePoint));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.QCoreServices.AnyAsync(s => s.Name == servicePoint.Name && 
                                                                                s.Guid != servicePoint.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for service point: {servicePoint.Name}!";
                throw new ArgumentException(errorMsg, nameof(servicePoint));
            }
        }

        protected virtual async Task<List<QCoreQueue>> GetSortedWaitingQueueList(QCoreServicePoint servicePoint)
        {
            //Sort queues by creation time
            SortedSet<QCoreQueue> queueSet = new SortedSet<QCoreQueue>(
                Comparer<QCoreQueue>.Create(
                    (lhs, rhs) =>  lhs.CreateTimeUTC.CompareTo(rhs.CreateTimeUTC)
                )
            );

            //Retrieve queues from DB
            await _context.Entry(servicePoint).Collection(sp => sp.Services).LoadAsync();
            foreach(var service in servicePoint.Services)
            {
                await _context.Entry(service).Collection(sp => sp.Queues).LoadAsync();
            }

            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                queueSet.UnionWith(
                    service.Queues.Where(q => q.StatusId == (int)QueueStatusEnum.Waiting));
            }

            //Load data that should appear
            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();

                _context.Entry(queue).State = EntityState.Detached;
            }

            return queueSet.ToList();
        }

        protected virtual async Task<List<QCoreQueue>> GetSortedStoredQueueList(QCoreServicePoint servicePoint)
        {
            //Sort queues by creation time
            SortedSet<QCoreQueue> queueSet = new SortedSet<QCoreQueue>(
                Comparer<QCoreQueue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.EndTimeUTC, rhs.EndTimeUTC)
                )
            );
            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                queueSet.UnionWith(
                    service.Queues.Where(q => q.StatusId == (int)QueueStatusEnum.Stored));
            }

            //Load data that should appear
            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.ToList();
        }


        protected virtual async Task<QCoreQueue?> GetServingQueuesAsync(QCoreServicePoint servicePoint)
        {
            return await _context.QCoreQueues
                                            .Include(x => x.Service)
                                            .Include(x => x.Status)    
                                            .Include(x => x.ServicePoint)    
                                            .SingleOrDefaultAsync(q => q.ServicePointId == servicePoint.Id
                                                                        && q.StatusId == (int)QueueStatusEnum.Serving);
        }

        protected virtual async Task<QCoreQueue?> EndServingQueuesAsync(QCoreServicePoint servicePoint)
        {
            var servingQueue = await GetServingQueuesAsync(servicePoint);
            if (servingQueue != null)
            {
                servingQueue = await _queueMgr.ChangeQueueStatusAsync(servingQueue, QueueStatusEnum.Ended);

            }

            return servingQueue;
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointAsync(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveServicePointHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointAsync(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveServicePointHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            var queryString = _context.QCoreServicePoints.Include(sp => sp.Services)
                                                              .ThenInclude(s => s.Queues)
                                                         .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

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
    }
}
