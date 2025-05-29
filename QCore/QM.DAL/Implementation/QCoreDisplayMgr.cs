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
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DAL.Implementation
{
    internal class QCoreDisplayMgr : IQCoreDisplayMgr
    {
        private readonly QCoreContextBase _context;
        private readonly ILogger<QCoreDisplayMgr> _logger;
        private readonly IQCoreServicePointMgr _servicePointMgr;

        private readonly int _queueNumToRetrieve = 50;
        private readonly int _missedQueueNumToRetrieve = 30;

        public QCoreDisplayMgr(QCoreContextBase context, ILogger<QCoreDisplayMgr> logger, IQCoreServicePointMgr servicePointMgr)
        {
            _context = context;
            _logger = logger;
            _servicePointMgr = servicePointMgr;
        }

        public async Task<QCoreDisplay> GetAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid);

            return display;
        }

        public async Task<QCoreDisplay> GetAsync(int id)
        {
            var display = await RetrieveDisplay(id);

            return display;
        }

        public async Task<List<QCoreDisplay>> GetListAsync()
        {
            return await _context.QCoreDisplays
                                            .Include(d => d.ServicePoints)
                                                .ThenInclude(s => s.Services)
                                            .Where(s => !s.IsDeleted)
                                            .ToListAsync();
        }

        public virtual async Task<QCoreDisplay> CreateAsync(QCoreDisplayCreateDto data)
        {
            var servicePointList = await RetrieveMappedServicePoints(data.MappedServicePointsList);

            var newDisplay = new QCoreDisplay
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                ServicePoints = servicePointList,
            };
            await ValidateDisplayBeforeUpdateInsert(newDisplay);

            var entity = await _context.QCoreDisplays.AddAsync(newDisplay);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<QCoreDisplay> EditAsync(QCoreDisplayEditDto data)
        {
            var display = await RetrieveDisplay(data.Guid, asTrackable: true);

            display.Name = data.Name.Trim();

            display.ServicePoints = await RetrieveMappedServicePoints(data.MappedServicePointsList);

            await ValidateDisplayBeforeUpdateInsert(display);

            var entity = _context.QCoreDisplays.Update(display);

            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<List<QCoreQueue>> GetQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);

            var servicePointList = display.ServicePoints;

            List<QCoreQueue> queues = new List<QCoreQueue>();

            foreach (QCoreServicePoint servicePoint in servicePointList)
            {
                //Retrieve queues currently being served by mapped service points
                var servingQueue = await _servicePointMgr.GetServingQueueAsync(servicePoint);

                if(servingQueue != null)
                    queues.Add(servingQueue);
            }

            /*
            //Use this to retrieve queues of specific statuses from services mapped to service points
            var mappedServices = await GetMappedServiceSet(display);
            var mappedNonWaitingQueues = await GetMappedQueuesSetFromServices(mappedServices);
            */

            return queues;
        }

        public virtual async Task<List<QCoreQueue>> GetMissedQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);

            var mappedServices = await GetMappedServiceSet(display);
            var mappedMissedQueues = await GetMappedMissedQueuesSet(mappedServices);

            return mappedMissedQueues;
        }



        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid, asTrackable: true);

            display.IsDeleted = true;

            _context.QCoreDisplays.Update(display);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }


        protected virtual async Task<List<QCoreServicePoint>> RetrieveMappedServicePoints(List<Guid> mappedServicePointsGuidList)
        {
            List<QCoreServicePoint> servicePointList = await _context.QCoreServicePoints
                                                                            .Include(sp => sp.Services)
                                                                            .AsTracking()
                                                                            .Where(s => mappedServicePointsGuidList.Contains(s.Guid)).ToListAsync();

            if (servicePointList.Count != mappedServicePointsGuidList.Count)
            {
                var differenceSet = mappedServicePointsGuidList.ExceptBy(servicePointList.Select(sp => sp.Guid), (guid) => guid);

                throw new ArgumentException($"Unable to find mapped service points with GUIDs {{{String.Join(",", differenceSet)}}}");
            }

            return servicePointList;
        }

        protected virtual async Task ValidateDisplayBeforeUpdateInsert(QCoreDisplay display)
        {
            if(display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {display.Guid}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.QCoreDisplays.AnyAsync(d => d.Name == display.Name &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for display: {display.Name}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }
        }

        protected virtual async Task<QCoreDisplay> RetrieveDisplay(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<QCoreDisplay> RetrieveDisplay(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<QCoreDisplay> RetrieveDisplayHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.QCoreDisplays
                                        .Include(d => d.ServicePoints)
                                            .ThenInclude(s => s.Services)
                                                .ThenInclude(s => s.Queues)                 
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var display = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if(display == null)
            {
                var errorMsg = $"Unable to find display with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return display;

        }


        protected virtual async Task<HashSet<QCoreService>> GetMappedServiceSet(QCoreDisplay display)
        {
            //Sort queues by creation time
            HashSet<QCoreService> serviceSet = new HashSet<QCoreService>();
            foreach (var servicePoint in display.ServicePoints)
            {
                if (servicePoint.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                serviceSet.UnionWith(
                    servicePoint.Services.Where(s => !s.IsDeleted));
            }

            return serviceSet;
        }

        protected virtual async Task<List<QCoreQueue>> GetMappedQueuesSetFromServices(HashSet<QCoreService> services)
        {
            //Sort queues by creation time
            SortedSet<QCoreQueue> queueSet = new SortedSet<QCoreQueue>(
                Comparer<QCoreQueue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.ServingTimeUTC, rhs.ServingTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                int[] releventQueueStatusArr =[(int)QueueStatusEnum.Serving,
                                              ];

                queueSet.UnionWith(
                    service.Queues.Where(q => releventQueueStatusArr.Contains(q.StatusId)));
            }

            //Load data that should appear
            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.ServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.Take(_queueNumToRetrieve).ToList();
        }

        protected virtual async Task<List<QCoreQueue>> GetMappedMissedQueuesSet(HashSet<QCoreService> services)
        {
            //Sort queues by creation time
            SortedSet<QCoreQueue> missQueueSet = new SortedSet<QCoreQueue>(
                Comparer<QCoreQueue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.EndTimeUTC, rhs.EndTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                missQueueSet.UnionWith(
                    service.Queues.Where(q => q.StatusId == (int)QueueStatusEnum.Missed));
            }

            //Load data that should appear
            foreach (var queue in missQueueSet)
            {
                await _context.Entry(queue).Reference(q => q.ServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return missQueueSet.Take(_missedQueueNumToRetrieve).ToList();
        }

    }
}
