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
    public class QueueMgr : QCoreQueueMgrB
    {
        private readonly QCoreContext _context;
        private readonly IMapper _mapper;

        public QueueMgr(QCoreContext context, ILogger<QueueMgr> logger, IMapper mapper, INodaClock clock, IQCoreQueueStatusMgr queueStatusMgr)
            :base(context, logger, mapper, clock, queueStatusMgr)
        {
        }

    }
}
