using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DAL.Implementation
{
    internal class QCoreServiceMgr : IQCoreServiceMgr
    {
        private readonly QCoreContextBase _context;
        private readonly ILogger<QCoreServiceMgr> _logger;

        private readonly int _queueNumberLength = 4;


        public QCoreServiceMgr(QCoreContextBase context, ILogger<QCoreServiceMgr> logger)
        {
            _context = context;
            _logger = logger;
        }


        public virtual async Task<QCoreService> GetAsync(Guid guid)
        {
            var service = await RetrieveService(guid);

            return service;
        }


        public virtual async Task<QCoreService> GetAsync(int id)
        {
            var service = await RetrieveService(id);

            return service;
        }

        public async Task<List<QCoreService>> GetListAsync()
        {
            return await _context.QCoreServices
                                    .Where(s => !s.IsDeleted)
                                    .ToListAsync();
        }


        public virtual async Task<QCoreService> CreateAsync(QCoreServiceCreateDto data)
        {
            var newService = new QCoreService
            {
                Name = data.Name.Trim(),
                QueuePrefix = data.QueuePrefix.Trim(),
                QueueStartRange = data.QueueStartRange.Trim(),
                QueueEndRange = data.QueueEndRange.Trim(),
                GeneratedQueueNumber = null,
                IsDeleted = false
            };

            await ValidateServiceBeforeUpdateInsert(newService);
            var service = await _context.QCoreServices.AddAsync(newService);
            await _context.SaveChangesAsync();

            return service.Entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var service = await RetrieveService(guid);

            service.IsDeleted = true;

            _context.QCoreServices.Update(service);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public virtual async Task<QCoreService> EditAsync(QCoreServiceEditDto data)
        {
            //Use locks to prevent concurrency issues with generated queue number
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var service = await RetrieveService(data.Guid);

                service.Name = data.Name.Trim();
                service.QueuePrefix = data.QueuePrefix.Trim();
                service.QueueStartRange = data.QueueStartRange.Trim();
                service.QueueEndRange = data.QueueEndRange.Trim();

                //Validate values
                await ValidateServiceBeforeUpdateInsert(service);

                _context.QCoreServices.Update(service);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return service;
            }


        }

        public async virtual Task<string> GenerateNextQueueNumber(Guid guid)
        {
            var service = await RetrieveService(guid);

            int startRange = int.Parse(service.QueueStartRange);
            int endRange = int.Parse(service.QueueEndRange);

            if (service.GeneratedQueueNumber != null)
            {
                int latestNumber = int.Parse(service.GeneratedQueueNumber);
                int newNumber = latestNumber + 1;

                if (newNumber > endRange)
                {
                    var errorMsg = $"Queue number exceeds end range for service of guid {guid}!";
                    throw new InvalidOperationException(errorMsg);
                }

                service.GeneratedQueueNumber = newNumber.ToString().PadLeft(_queueNumberLength, '0');

                _context.QCoreServices.Update(service);

                return (service.QueuePrefix ?? "") + (service.GeneratedQueueNumber);
            }
            else
            {
                service.GeneratedQueueNumber = startRange.ToString().PadLeft(_queueNumberLength, '0');

                _context.QCoreServices.Update(service);

                return (service.QueuePrefix ?? "") + (service.GeneratedQueueNumber);
            }
        }

        public async virtual Task<string> GenerateNextQueueNumberAndSaveAsync(Guid guid)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var queueNumber = await GenerateNextQueueNumber(guid);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return queueNumber;
            }
        }
        protected virtual async Task ValidateServiceBeforeUpdateInsert(QCoreService service)
        {
            if(service.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service of {service.Guid}!";
                throw new ArgumentException(errorMsg, nameof(service));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.QCoreServices.AnyAsync(s => s.Name == service.Name &&
                                                                                !s.IsDeleted &&
                                                                                s.Guid != service.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for service: {service.Name}!";
                throw new ArgumentException(errorMsg, nameof(service));
            }

            //Ensure the QueueStartRange and QueueEndRange are valid
            int startRange = int.Parse(service.QueueStartRange);
            int endRange = int.Parse(service.QueueEndRange);

            if (startRange >= endRange)
            {
                var errorMsg = $"Queue Start Range cannot be less than Queue End Range";
                throw new ArgumentException(errorMsg);
            }

            //Reset generated queue number if it falls out of range
            if (service.GeneratedQueueNumber != null)
            {
                int latestNumber = int.Parse(service.GeneratedQueueNumber);

                if(latestNumber < startRange || latestNumber > endRange) {
                    service.GeneratedQueueNumber = null;
                }
            }
        }

        protected virtual async Task<QCoreService> RetrieveService(Guid guid, bool throwIfDeleted = true)
        {
            var service = await _context.QCoreServices
                                            .SingleOrDefaultAsync(s => s.Guid == guid);

            if(service == null)
            {
                var errorMsg = $"Unable to find service with guid of {guid}";
                throw new ArgumentException(errorMsg, nameof(guid));
            }

            if(throwIfDeleted && service.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service of {guid}!";
                throw new ArgumentException(errorMsg, nameof(guid));
            }

            return service;
        }

        protected virtual async Task<QCoreService> RetrieveService(int id, bool throwIfDeleted = true)
        {
            var service = await _context.QCoreServices
                                            .SingleOrDefaultAsync(s => s.Id == id);

            if(service == null)
            {
                var errorMsg = $"Unable to find service with id of {id}";
                throw new ArgumentException(errorMsg, nameof(id));
            }

            if(throwIfDeleted && service.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service of id {id}!";
                throw new ArgumentException(errorMsg, nameof(id));
            }

            return service;
        }

        protected virtual async Task<QCoreService> RetrieveServiceHelper(Guid? guid, int? id, bool throwIfDeleted = true)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var service = await _context.QCoreServices
                                            .SingleOrDefaultAsync(s => s.Id == id || s.Guid == guid);

            if(service == null)
            {
                var errorMsg = $"Unable to find service with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && service.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            return service;
        }
    }
}
