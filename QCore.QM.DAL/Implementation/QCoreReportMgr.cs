using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NodaTime;
using QCore.QM.Common;
using Microsoft.IdentityModel.Tokens;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreReportMgr : IQCoreReportMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreReportMgr> _logger;

        public QCoreReportMgr(QCoreContext context, ILogger<QCoreReportMgr> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Queue>> GetQueueReportAsync(DateTime startDate, DateTime endDate, string queueFilter)
        {
            return await _context.Queues.FromSqlInterpolated<Queue>($"CALL basic_report()").ToListAsync();
        }

        public async Task<QueueReportByServiceWithWaitingTimeDto> GetQueueReportByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceWithWaitingTimeDto report = new QueueReportByServiceWithWaitingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceWithWaitingTimeInnerValue>($@"CALL queue_report_by_service_with_waiting_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(dataset);

            return report;
        }

        public async Task<QueueReportByServiceWithServingTimeDto> GetQueueReportByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceWithServingTimeDto report = new QueueReportByServiceWithServingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceWithServingTimeInnerValue>($@"CALL queue_report_by_service_with_serving_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.List = dataset;

            return report;
        }
    }
}
