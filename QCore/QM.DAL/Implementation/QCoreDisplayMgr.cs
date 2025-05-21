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

        public QCoreDisplayMgr(QCoreContextBase context, ILogger<QCoreDisplayMgr> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<QCoreDisplay> GetAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid);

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
            var servicePointList = await _context.QCoreServicePoints.Where(s => data.MappedServicePointsList.Contains(s.Guid)).ToListAsync();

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
            var display = await RetrieveDisplay(data.Guid);

            display.Name = data.Name.Trim();

            display.ServicePoints = await _context.QCoreServicePoints.Where(s => data.MappedServicePointsList.Contains(s.Guid)).ToListAsync();

            await ValidateDisplayBeforeUpdateInsert(display);

            var entity = _context.QCoreDisplays.Update(display);

            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<List<QCoreQueue>> GetQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);

            var mappedServices = await GetMappedServiceSet(display);
            var mappedNonWaitingQueues = await GetMappedQueusSet(mappedServices);

            return mappedNonWaitingQueues;
        }


        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid);

            display.IsDeleted = true;

            _context.QCoreDisplays.Update(display);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        protected virtual async Task ValidateDisplayBeforeUpdateInsert(QCoreDisplay display)
        {
            if(display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {display.Guid}!";
                throw new InvalidOperationException(errorMsg);
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.QCoreDisplays.AnyAsync(d => d.Name == display.Name &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for display: {display.Name}!";
                throw new InvalidOperationException(errorMsg);
            }
        }

        protected virtual async Task<QCoreDisplay> RetrieveDisplay(Guid guid, bool throwIfDeleted = true)
        {
            var display = await _context.QCoreDisplays
                                    .Include(d => d.ServicePoints)
                                        .ThenInclude(s => s.Services)
                                            .ThenInclude(s => s.Queues)
                                    .SingleOrDefaultAsync(s => s.Guid == guid);

            if(display == null)
            {
                var errorMsg = $"Unable to find display with guid of {guid}";
                throw new ArgumentException(errorMsg, nameof(guid));
            }

            if(throwIfDeleted && display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {guid}!";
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

        protected virtual async Task<List<QCoreQueue>> GetMappedQueusSet(HashSet<QCoreService> services)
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
                queueSet.UnionWith(
                    service.Queues.Where(q => q.StatusId != (int)QueueStatusEnum.Waiting));
            }

            return queueSet.ToList();
        }

    }
}
