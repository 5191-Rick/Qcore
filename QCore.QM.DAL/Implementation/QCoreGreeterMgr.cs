using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Runtime.InteropServices;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreGreeterMgr : IQCoreGreeterMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreGreeterMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueMgr _queueMgr;

        public QCoreGreeterMgr(QCoreContext context, 
                                    ILogger<QCoreGreeterMgr> logger, 
                                    IQCoreServiceMgr serviceMgr, 
                                    IQCoreQueueMgr queueMgr
                                    )
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _queueMgr = queueMgr;
        }

        public virtual async Task<List<Queue>> GetQueueListAsync(string queueNumberFilter)
        {
            var queueListQuery = _context.Queues
                                        .Include(x => x.QueueJourneys)
                                        .Include(x => x.Status)
                                        .Include(x => x.Service)
                                        .Include(x => x.CurrentServicePoint)
                                        .Where(q => !q.IsArchived)
                                        .OrderByDescending(q => q.CreateTimeUTC).AsQueryable();

            if (!queueNumberFilter.IsNullOrEmpty())
                queueListQuery = queueListQuery.Where(q => q.QueueNumber.Contains(queueNumberFilter));

            var queueList = await queueListQuery.ToListAsync();
                                        
            return queueList;
        }

        public virtual async Task<Queue?> CreateQueueAsync(Guid serviceGuid, string remarks, User user)
        {
            var service = await _serviceMgr.GetAsync(serviceGuid);

            _logger.LogTrace($"Greeter is called to create a queue of service {service.Name}");

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);

            var queue = await _queueMgr.CreateQueueViaGreeterAsync(service, nextQueueNum, remarks, user);

            return await RetrieveQueueContentsFromContextAsync(queue);
        }

        public async Task<Queue?> EditQueueRemarksAsync(Guid queueGuid, string remarks, User user)
        {
            var queue = await _queueMgr.GetAsync(queueGuid);

            var editedQueue = await _queueMgr.EditQueueRemarksAsync(queue, remarks, user);

            return editedQueue;
        }

        public async Task<Queue?> AddQueueRemarksAsync(Guid queueGuid, string remarks, User user)
        {
            var queue = await _queueMgr.GetAsync(queueGuid);

            var editedQueue = await _queueMgr.AddQueueRemarksAsync(queue, remarks, user);

            return editedQueue;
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
    }
}
