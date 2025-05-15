using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.Helper;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NodaTime;
using QCore.QM.DAL.Interface;
using TestingGround.Database;

namespace QCore.QM.DAL.Implementation
{
    public class QueueMgr : QCoreQueueMgr
    {
        private readonly QCoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<QueueMgr> _logger;
        private readonly INodaClock _clock;


        public QueueMgr(QCoreContext context, ILogger<QueueMgr> logger, IMapper mapper, INodaClock clock)
            :base(context, logger, mapper, clock)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _clock = clock;
        }

        public override async Task<QCoreQueueDto> AddQueue()
        {   
            var qCoreQueue = NewBasicQueue((int)QueueStatusEnum.CustomStatus1);
            qCoreQueue.QueueNumber = "CustomQueueNumber";

            Queue newQueue = new Queue();
            newQueue.QCoreQueue = qCoreQueue;

            await _context.Queues.AddAsync(newQueue);
            await _context.SaveChangesAsync();

            return _mapper.Map<QCoreQueueDto>(qCoreQueue);
        }
    }
}
