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
    public class QueueMgr : IQueueMgr
    {
        private readonly QcoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<QueueMgr> _logger;
        private readonly INodaClock _clock;


        public QueueMgr(QcoreContext context, ILogger<QueueMgr> logger, IMapper mapper, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _clock = clock;
        }

        // CallNextAsync method from CallQueue class
        public async Task<QueueDto?> CallNextAsync()
        {
            var nextQueue = await _context.Queues
                .Where(q => q.StatusId == (int)QueueStatusEnum.Waiting)
                .OrderBy(q => q.CreateTimeUTC)
                .FirstOrDefaultAsync();

            if (nextQueue == null)
            {
                return null;
            }

            nextQueue.StatusId = (int)QueueStatusEnum.Serving;
            nextQueue.ServingTimeUTC = _clock.Now;

            await _context.SaveChangesAsync();

            // write to DTO to db
            return _mapper.Map<QueueDto>(nextQueue);
        }

        // AddQueue method from RegisterQueue class
        public async Task<QueueDto> AddQueue()
        {
            Console.WriteLine("AddQueueAsync: started");
            var defaultStatus = await GetDefaultStatusAsync("Waiting");
            Console.WriteLine("defaultStatus is null? " + (defaultStatus == null));

            if (defaultStatus == null)
            {
                throw new Exception("Default status 'Waiting' not found.");
            }

            var queueNumber = $"Q{_clock.Now.ToDateTimeUtc():yyyyMMddHHmmss}";
            _logger.LogTrace("Datetime generated ");

            var newQueue = new QCore.QM.Database.Queue
            {
                QueueNumber = queueNumber,
                CreateTimeUTC = _clock.Now,
                StatusId = defaultStatus.Id
            };

            await _context.Queues.AddAsync(newQueue);
            await _context.SaveChangesAsync();

            return _mapper.Map<QueueDto>(newQueue);
        }

        public async Task<List<QueueDto>> GetQueues() //this is a read function 
        {
            _logger.LogTrace("Getting queues...");

            var list = await _context.Queues
                                    .Include(x => x.Status) /// public virtual
                                    .ToListAsync();

            _logger.LogTrace("Done with getting queues...");

            var mappedList = _mapper.Map<List<QueueDto>>(list);

            return mappedList;
        }

        // Helper method to get default status from the database
        private async Task<QueueStatus?> GetDefaultStatusAsync(string statusName)
        {
            return await _context.QueueStatuses.FirstOrDefaultAsync(s => s.Name == statusName);
        }
    }
}
