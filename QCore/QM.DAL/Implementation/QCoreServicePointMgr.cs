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
            var serviceList = await _context.QCoreServices.Where(s => data.MappedServicesList.Contains(s.Guid)).ToListAsync();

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
            var servicePoint = await RetrieveServicePointAsync(guid);

            servicePoint.IsDeleted = true;

            _context.QCoreServicePoints.Update(servicePoint);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public virtual async Task<QCoreServicePoint> EditAsync(QCoreServicePointEditDto data)
        {
            //Use locks to prevent concurrency issues with generated queue number
            var servicePoint = await RetrieveServicePointAsync(data.Guid);

            servicePoint.Name = data.Name.Trim();
            servicePoint.Services = await _context.QCoreServices.Where(s => data.MappedServicesList.Contains(s.Guid)).ToListAsync();

            //Validate values
            await ValidateServicePointBeforeUpdateInsert(servicePoint);

            _context.QCoreServicePoints.Update(servicePoint);
            await _context.SaveChangesAsync();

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
                                                .ThenInclude(s => s.Queues)
                                                    .ThenInclude(q => q.ServicePoint)
                                            .Include(s => s.Services)
                                                .ThenInclude(s => s.ServicePoints)
                                            .Where(s => !s.IsDeleted)
                                            .ToListAsync();
        }

        public virtual async Task<List<QCoreQueue>> GetQueueListAsync(Guid guid)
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

            var servingQueue = await GetServingQueueAsync(servicePoint);
            if (servingQueue != null)
            {
                _queueMgr.ChangeQueueStatus(servingQueue, QueueStatusEnum.Ended);
            }

            var nextQueue = queueList.FirstOrDefault();

            if (nextQueue != null)
            {
                _queueMgr.ChangeQueueStatus(nextQueue, QueueStatusEnum.Serving);

                nextQueue.ServicePointId = servicePoint.Id;
                _context.QCoreQueues.Update(nextQueue);
            }

            await _context.SaveChangesAsync();

            return nextQueue;
        }

        public virtual async Task<QCoreQueue> CallQueueAsync(Guid guid, Guid queueGuid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queue = await _queueMgr.GetAsync(queueGuid);

            await EndServingQueueAsync(servicePoint);

            if (queue != null)
            {
                _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Serving);

                queue.ServicePointId = servicePoint.Id;
            }

            return queue;
        }

        public virtual async Task<QCoreQueue> MissQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to miss a queue when it's not serving any queue");
            }

            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Missed);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreQueue> StoreQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Stored);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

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

            return reactivatedQueue;
        }

        public virtual async Task<QCoreQueue> EndQueueAsync(Guid guid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to end a queue when it's not serving any queue");
            }

            _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Ended);

            var entity = _context.QCoreQueues.Update(queue);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreQueue> TransferQueueAsync(Guid guid, Guid serviceGuid)
        {
            var servicePoint = await RetrieveServicePointAsync(guid);
            var queueList = await GetSortedWaitingQueueList(servicePoint);
            var newService = await _serviceMgr.GetAsync(serviceGuid);

            var queue = await GetServingQueueAsync(servicePoint);
            if (queue == null)
            {
                throw new InvalidOperationException($"Service Point {servicePoint.Name} attempted to store a queue when it's not serving any queue");
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                _queueMgr.ChangeQueueStatus(queue, QueueStatusEnum.Transferred);

                _context.QCoreQueues.Update(queue);

                //Create new transferred queue
                var newQueue = await _queueMgr.CreateQueueAsync(newService, queue.QueueNumber, queue);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return newQueue;
            }
        }

        public virtual async Task<QCoreQueue?> CreateQueueAsync(Guid guid, Guid serviceGuid)
        {

            var servicePoint = await RetrieveServicePointAsync(guid);
            var service = await _serviceMgr.GetAsync(serviceGuid);

            _logger.LogTrace($"Service point {servicePoint.Name} is called to create a queue of service {service.Name}");

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service.Guid);

            var queue = await _queueMgr.CreateQueueAsync(service, nextQueueNum);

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
            foreach (var service in servicePoint.Services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                queueSet.UnionWith(
                    service.Queues.Where(q => q.StatusId == (int)QueueStatusEnum.Waiting));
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

            return queueSet.ToList();
        }


        protected virtual async Task<QCoreQueue?> GetServingQueueAsync(QCoreServicePoint servicePoint)
        {
            return await _context.QCoreQueues
                                            .Include(x => x.Status)    
                                            .SingleOrDefaultAsync(q => q.ServicePointId == servicePoint.Id
                                                                        && q.StatusId == (int)QueueStatusEnum.Serving);

        }

        protected virtual async Task<QCoreQueue?> EndServingQueueAsync(QCoreServicePoint servicePoint)
        {
            var servingQueue = await GetServingQueueAsync(servicePoint);
            if (servingQueue != null)
            {
                _queueMgr.ChangeQueueStatus(servingQueue, QueueStatusEnum.Ended);
            }

            return servingQueue;
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointAsync(Guid guid, bool throwIfDeleted = true)
        {
            return await RetrieveServicePointHelper(guid, null, throwIfDeleted);
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointAsync(int id, bool throwIfDeleted = true)
        {
            return await RetrieveServicePointHelper(null, id, throwIfDeleted);
        }

        protected virtual async Task<QCoreServicePoint> RetrieveServicePointHelper(Guid? guid, int? id, bool throwIfDeleted = true)
        {
            var servicePoint = await _context.QCoreServicePoints
                                            .Include(s => s.Services)
                                                .ThenInclude(s => s.Queues)
                                                    .ThenInclude(q => q.ServicePoint)
                                            .Include(s => s.Services)
                                                .ThenInclude(s => s.ServicePoints)
                                            .Include(s => s.Services)
                                                .ThenInclude(s => s.Queues)
                                                    .ThenInclude(s => s.Status)
                                            .SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);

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
