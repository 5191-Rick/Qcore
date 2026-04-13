using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MimeKit.Text;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreServiceMgr : IQCoreServiceMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreServiceMgr> _logger;

        private readonly int _queueNumberLength = 4;


        public QCoreServiceMgr(QCoreContext context, ILogger<QCoreServiceMgr> logger)
        {
            _context = context;
            _logger = logger;
        }


        public virtual async Task<Service> GetAsync(Guid guid)
        {
            var service = await RetrieveService(guid);

            return service;
        }


        public virtual async Task<Service> GetAsync(int id)
        {
            var service = await RetrieveService(id);

            return service;
        }

        public async Task<List<Service>> GetListAsync()
        {
            return await _context.Services
                                    .Where(s => !s.IsDeleted)
                                    .ToListAsync();
        }

        public async Task<List<Service>> GetAppointmentServiceListAsync()
        {
            return await _context.Services
                                    .Where(s => !s.IsDeleted && s.AllowAppointments)
                                    .ToListAsync();
        }


        public virtual async Task<Service> CreateAsync(QCoreServiceCreateDto data)
        {
            var newService = new Service
            {
                Name = data.Name.Trim(),
                QueuePrefix = data.QueuePrefix.Trim(),
                QueueStartRange = data.QueueStartRange.Trim(),
                QueueEndRange = data.QueueEndRange.Trim(),
                GeneratedQueueNumber = null,
                AllowAppointments = data.AllowAppointments,
                IsDeleted = false
            };

            await ValidateServiceBeforeUpdateInsert(newService);
            var service = await _context.Services.AddAsync(newService);
            await _context.SaveChangesAsync();

            return service.Entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var service = await RetrieveService(guid, asTracking:true);

            service.IsDeleted = true;

            _context.Services.Update(service);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public virtual async Task<Service> EditAsync(QCoreServiceEditDto data)
        {
            //Use locks to prevent concurrency issues with generated queue number
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var service = await RetrieveService(data.Guid, asTracking:true);

                service.Name = data.Name.Trim();
                service.QueuePrefix = data.QueuePrefix.Trim();
                service.QueueStartRange = data.QueueStartRange.Trim();
                service.QueueEndRange = data.QueueEndRange.Trim();
                service.AllowAppointments = data.AllowAppointments;

                //Validate values
                await ValidateServiceBeforeUpdateInsert(service);

                _context.Services.Update(service);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return service;
            }
        }

        public async Task<int> GetWaitingQueuesCountAsync(Service service)
        {
            var relevantServices = await _context.Services.Include(s => s.Queues.Where(q => !q.IsArchived &&
                                                                                            q.StatusId == (int)QueueStatusEnum.Waiting))
                                                          .Where(s => s.QueuePrefix == service.QueuePrefix)
                                                          .ToListAsync();

            var queuesWaiting = 0;
            foreach(var s in relevantServices)
            {
                queuesWaiting += s.Queues.Count();
            }

            return queuesWaiting;

        }

        public async virtual Task<string> GenerateNextQueueNumber(Service service)
        {
            int startRange = int.Parse(service.QueueStartRange);
            int endRange = int.Parse(service.QueueEndRange);

            if (service.GeneratedQueueNumber != null)
            {
                var serviceEntity = _context.Entry(service).Entity;

                int latestNumber = int.Parse(serviceEntity.GeneratedQueueNumber);
                int newNumber = latestNumber + 1;

                if (newNumber > endRange)
                {
                    var errorMsg = $"Queue number exceeds end range for service of guid {serviceEntity.Guid}!";
                    throw new InvalidOperationException(errorMsg);
                }

                serviceEntity.GeneratedQueueNumber = newNumber.ToString().PadLeft(_queueNumberLength, '0');

                _context.Services.Update(serviceEntity);

                return (service.QueuePrefix ?? "") + (serviceEntity.GeneratedQueueNumber);
            }
            else
            {
                service.GeneratedQueueNumber = startRange.ToString().PadLeft(_queueNumberLength, '0');

                _context.Services.Update(service);

                return (service.QueuePrefix ?? "") + (service.GeneratedQueueNumber);
            }
        }

        public async virtual Task<string> GenerateNextQueueNumberAndSaveAsync(Service service)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var queueNumber = await GenerateNextQueueNumber(service);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return queueNumber;
            }
        }
        protected virtual async Task ValidateServiceBeforeUpdateInsert(Service service)
        {
            if(service.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted service of {service.Guid}!";
                throw new ArgumentException(errorMsg, nameof(service));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.Services.AnyAsync(s => s.Name == service.Name &&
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

            //Try to find for Queue number collisions
            var samePrefixServices = await _context.Services.Where(s => s.QueuePrefix == service.QueuePrefix &&
                                                                                !s.IsDeleted &&
                                                                                s.Guid != service.Guid).ToListAsync();
            foreach (var row in samePrefixServices) {
                var rowStartRange = int.Parse(row.QueueStartRange);
                var rowEndRange = int.Parse(row.QueueEndRange);

                if(rowStartRange <= endRange &&
                   startRange <= rowEndRange)
                {
                    //Number collision has occured
                    var errorMsg = $"Queue number range colided with another service";
                    throw new ArgumentException(errorMsg);
                }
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

        protected virtual async Task<Service> RetrieveService(Guid guid, bool throwIfDeleted = true, bool asTracking = false)
        {
            return await RetrieveServiceHelper(guid, null, throwIfDeleted, asTracking);
        }

        protected virtual async Task<Service> RetrieveService(int id, bool throwIfDeleted = true, bool asTracking = false)
        {
            return await RetrieveServiceHelper(null, id, throwIfDeleted, asTracking);
        }

        protected virtual async Task<Service> RetrieveServiceHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Services.AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var service = await queryString.SingleOrDefaultAsync(s => s.Id == id || s.Guid == guid);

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
