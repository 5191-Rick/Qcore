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
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreReportMgr : IQCoreReportMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreReportMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreUserMgr _userMgr;

        public QCoreReportMgr(QCoreContext context, 
                              ILogger<QCoreReportMgr> logger, 
                              IQCoreServiceMgr serviceMgr, 
                              IQCoreServicePointMgr servicePointMgr, 
                              IQCoreUserMgr userMgr)
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _servicePointMgr = servicePointMgr;
            _userMgr = userMgr;
        }

        public async Task<QueueReportByServiceWithWaitingTimeDto> GetQueueReportByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var services = await ValidateServiceFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceWithWaitingTimeDto report = new QueueReportByServiceWithWaitingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceWithWaitingTimeInnerValue>($@"CALL queue_report_by_service_with_waiting_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<MemoryStream> GetExcelByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            var report = await GetQueueReportByServiceWithWaitingTimeAsync(startDate, endDate, serviceGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            //Fill headers
            var title = "Queue Report By Service (Waiting Time)";
            var titleCell = worksheet.Row(1).FirstCell();
            titleCell.SetValue(title);

            var headers = new List<string> { "Service", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            var headerCell = titleCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var header in headers)
            {
                headerCell.SetValue(header);
                headerCell = headerCell.CellRight();
            }

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.ServiceName)
                    .CellRight().SetValue(data.LessThanTenMinsCount)
                    .CellRight().SetValue(data.TenToTwentyMinsCount)
                    .CellRight().SetValue(data.TwentyToThirtyMinsCount)
                    .CellRight().SetValue(data.ThirtyToFortyMinsCount)
                    .CellRight().SetValue(data.FortyToFiftyMinsCount)
                    .CellRight().SetValue(data.FiftyToSixtyMinsCount)
                    .CellRight().SetValue(data.MoreThanSixtyMinsCount)
                    .CellRight().SetValue(data.Count)
                    .CellRight().SetValue(data.AvgTime)
                    .CellRight().SetValue(data.MinTime)
                    .CellRight().SetValue(data.MaxTime);

                dataCell = dataCell.WorksheetRow().RowBelow().FirstCell();
            }

            var footerCell = dataCell.WorksheetRow().RowBelow().FirstCell();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }

        public async Task<MemoryStream> GetExcelByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            var report = await GetQueueReportByServiceWithServingTimeAsync(startDate, endDate, serviceGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            //Fill headers
            var title = "Queue Report By Service (Serving Time)";
            var titleCell = worksheet.Row(1).FirstCell();
            titleCell.SetValue(title);

            var headers = new List<string> { "Service", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            var headerCell = titleCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var header in headers)
            {
                headerCell.SetValue(header);
                headerCell = headerCell.CellRight();
            }

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.ServiceName)
                    .CellRight().SetValue(data.LessThanTenMinsCount)
                    .CellRight().SetValue(data.TenToTwentyMinsCount)
                    .CellRight().SetValue(data.TwentyToThirtyMinsCount)
                    .CellRight().SetValue(data.ThirtyToFortyMinsCount)
                    .CellRight().SetValue(data.FortyToFiftyMinsCount)
                    .CellRight().SetValue(data.FiftyToSixtyMinsCount)
                    .CellRight().SetValue(data.MoreThanSixtyMinsCount)
                    .CellRight().SetValue(data.Count)
                    .CellRight().SetValue(data.AvgTime)
                    .CellRight().SetValue(data.MinTime)
                    .CellRight().SetValue(data.MaxTime);

                dataCell = dataCell.WorksheetRow().RowBelow().FirstCell();
            }

            var footerCell = dataCell.WorksheetRow().RowBelow().FirstCell();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;
        }

        public async Task<QueueReportByServiceWithServingTimeDto> GetQueueReportByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var services = await ValidateServiceFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceWithServingTimeDto report = new QueueReportByServiceWithServingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceWithServingTimeInnerValue>($@"CALL queue_report_by_service_with_serving_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByServicePointWithWaitingTimeDto> GetQueueReportByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var servicePoints = await ValidateServicePointFilter(servicePointGuidsList);

            string servicePointFilter = Newtonsoft.Json.JsonConvert.SerializeObject(servicePointGuidsList);

            QueueReportByServicePointWithWaitingTimeDto report = new QueueReportByServicePointWithWaitingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServicePointWithWaitingTimeInnerValue>($@"CALL queue_report_by_servicepoint_with_waiting_time_sp({startDate}, {endDate}, {servicePointFilter})").ToListAsync();

            report.FillReport(startDate, endDate, servicePoints.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByServicePointWithServingTimeDto> GetQueueReportByServicePointWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var services = await ValidateServicePointFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServicePointWithServingTimeDto report = new QueueReportByServicePointWithServingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServicePointWithServingTimeInnerValue>($@"CALL queue_report_by_servicepoint_with_serving_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByUserWithWaitingTimeDto> GetQueueReportByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var users = await ValidateUserFilter(userGuidsList);

            string userFilter = Newtonsoft.Json.JsonConvert.SerializeObject(userGuidsList);

            QueueReportByUserWithWaitingTimeDto report = new QueueReportByUserWithWaitingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByUserWithWaitingTimeInnerValue>($@"CALL queue_report_by_user_with_waiting_time_sp({startDate}, {endDate}, {userFilter})").ToListAsync();

            report.FillReport(startDate, endDate, users.Select(x => x.UserName).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByUserWithServingTimeDto> GetQueueReportByUserWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            ValidateDatesForQueueReport(startDate, endDate);
            var users = await ValidateUserFilter(userGuidsList);

            string userFilter = Newtonsoft.Json.JsonConvert.SerializeObject(userGuidsList);

            QueueReportByUserWithServingTimeDto report = new QueueReportByUserWithServingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByUserWithServingTimeInnerValue>($@"CALL queue_report_by_user_with_serving_time_sp({startDate}, {endDate}, {userFilter})").ToListAsync();

            report.FillReport(startDate, endDate, users.Select(x => x.UserName).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByDateWithWaitingTimeDto> GetQueueReportByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForQueueReport(startDate, endDate);

            QueueReportByDateWithWaitingTimeDto report = new QueueReportByDateWithWaitingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByDateWithWaitingTimeInnerValue>($@"CALL queue_report_by_date_with_waiting_time_sp({startDate}, {endDate})").ToListAsync();

            report.FillReport(startDate, endDate, dataset);

            return report;
        }

        public async Task<QueueReportByDateWithServingTimeDto> GetQueueReportByDateWithServingTimeAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForQueueReport(startDate, endDate);

            QueueReportByDateWithServingTimeDto report = new QueueReportByDateWithServingTimeDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByDateWithServingTimeInnerValue>($@"CALL queue_report_by_date_with_serving_time_sp({startDate}, {endDate})").ToListAsync();

            report.FillReport(startDate, endDate, dataset);

            return report;
        }

        private void ValidateDatesForQueueReport(DateTime startDate, DateTime endDate)
        {
            if(startDate > endDate)
            {
                throw new ArgumentException("Start Date is after End Date!", startDate.GetType().Name);
            }
        }

        private async Task<List<Service>> ValidateServiceFilter(List<Guid> guids)
        {
            List<Service> serviceList = new List<Service>();

            if(guids.IsNullOrEmpty())
            {
                //No filter added, treat as "ALL" in report
                return serviceList;
            }

            foreach (Guid guid in guids)
            {
                var service = await _serviceMgr.GetAsync(guid);
                if (service == null)
                {
                    throw new ArgumentException("Service List contains GUID that isn't valid in the database!");
                }

                serviceList.Add(service);
            }

            return serviceList;
        }

        private async Task<List<ServicePoint>> ValidateServicePointFilter(List<Guid> guids)
        {
            List<ServicePoint> servicePointList = new List<ServicePoint>();

            if(guids.IsNullOrEmpty())
            {
                //No filter added, treat as "ALL" in report
                return servicePointList;
            }

            foreach (Guid guid in guids)
            {
                var servicePoint = await _servicePointMgr.GetAsync(guid);
                if (servicePoint == null)
                {
                    throw new ArgumentException("Service Point List contains GUID that isn't valid in the database!");
                }

                servicePointList.Add(servicePoint);
            }

            return servicePointList;
        }

        private async Task<List<User>> ValidateUserFilter(List<Guid> guids)
        {
            List<User> userList = new List<User>();

            if(guids.IsNullOrEmpty())
            {
                //No filter added, treat as "ALL" in report
                return userList;
            }

            foreach (Guid guid in guids)
            {
                var user = await _userMgr.GetAsync(guid);
                if (user == null)
                {
                    throw new ArgumentException("User List contains GUID that isn't valid in the database!");
                }

                userList.Add(user);
            }

            return userList;
        }

    }
}
