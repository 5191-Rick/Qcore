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
using QCore.QM.Clock.Interface;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreReportMgr : IQCoreReportMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreReportMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IMapper _mapper;
        private readonly INodaClock _clock;

        public QCoreReportMgr(QCoreContext context, 
                              ILogger<QCoreReportMgr> logger, 
                              IQCoreServiceMgr serviceMgr, 
                              IQCoreServicePointMgr servicePointMgr, 
                              IMapper mapper,
                              INodaClock clock,
                              IQCoreUserMgr userMgr)
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _servicePointMgr = servicePointMgr;
            _userMgr = userMgr;
            _mapper = mapper;
            _clock = clock;
        }

        public async Task<QueueAuditReportDto> GetQueueAuditReportAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForQueueReport(startDate, endDate);

            LocalDateTime localStart = LocalDateTime.FromDateTime(startDate);
            LocalDateTime localEnd = LocalDateTime.FromDateTime(endDate);
            var startUtc = _clock.ToInstant(localStart);
            var endUtc= _clock.ToInstant(localEnd);

            QueueAuditReportDto report = new QueueAuditReportDto();
            var queues = await _context.Queues
                                            .Include(q => q.QueueJourneys)
                                                .ThenInclude(qj => qj.Status)
                                            .Include(q => q.QueueJourneys)
                                                .ThenInclude(qj => qj.ServicePoint)
                                            .Include(q => q.QueueJourneys)
                                                .ThenInclude(qj => qj.User)
                                            .Include(q => q.QueueJourneys)
                                                .ThenInclude(qj => qj.Service)
                                            .Include(q => q.QueueJourneys)
                                                .ThenInclude(qj => qj.QueueJourneyAction)
                                            .Where(q => q.CreateTimeUTC >= startUtc && q.CreateTimeUTC < endUtc)
                                            .AsSplitQuery()
                                            .ToListAsync();

            var dto = _mapper.Map<List<QueueAuditReportQueueDto>>(queues);
            report.FillReport(startDate, endDate, dto);

            return report;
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

        public async Task<MemoryStream> GetExcelByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            var report = await GetQueueReportByServiceWithWaitingTimeAsync(startDate, endDate, serviceGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Service", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Services", report.FilteredServices) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Service (Waiting Time)", headers, report.StartDate, report.EndDate, extraFilters);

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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");

            worksheet.Columns().AdjustToContents();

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

            var headers = new List<string> { "Service", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Services", report.FilteredServices) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Service (Serving Time)", headers, report.StartDate, report.EndDate, extraFilters);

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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");


            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;
        }

        public IXLCell FillQueueReportExcelHeaders(IXLWorksheet worksheet, string title, List<string> headers, DateTime startDate, DateTime endDate, List<Tuple<string, string>> extraFilterList)
        {
            var titleCell = worksheet.Row(1).FirstCell();
            titleCell.SetValue(title)
                   .Style.Font.Bold = true;

            var filterCell = titleCell.WorksheetRow().RowBelow().FirstCell();
            filterCell = filterCell.SetValue("Date:").CellRight();
            worksheet.AsRange().Range(filterCell, filterCell.CellRight()).Merge();
            filterCell = filterCell.SetValue($"{startDate.ToString("dd/MM/yyyy")} - {endDate.ToString("dd/MM/yyyy")}");
            foreach(var extraFilter in extraFilterList)
            {
                filterCell = filterCell.WorksheetRow().RowBelow().FirstCell().SetValue($"{extraFilter.Item1}:").CellRight().SetValue($"{extraFilter.Item2}");
            }

            var headerCell = filterCell.WorksheetRow().RowBelow().FirstCell();
            foreach (var header in headers)
            {
                headerCell.SetValue(header)
                               .Style.Fill.BackgroundColor = XLColor.AshGrey;
                headerCell = headerCell.CellRight();
            }

            return headerCell;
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

        public async Task<MemoryStream> GetExcelByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList)
        {
            var report = await GetQueueReportByServicePointWithWaitingTimeAsync(startDate, endDate, servicePointGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Service Point", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Service Points", report.FilteredServicePoints) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Service Point (Waiting Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.ServicePointName)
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");

            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }

        public async Task<MemoryStream> GetExcelByServicePointWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList)
        {
            var report = await GetQueueReportByServicePointWithServingTimeAsync(startDate, endDate, servicePointGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Service Point", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Service Points", report.FilteredServicePoints) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Service Point (Serving Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.ServicePointName)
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");


            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;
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


        public async Task<MemoryStream> GetExcelByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            var report = await GetQueueReportByUserWithWaitingTimeAsync(startDate, endDate, userGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "User", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Users", report.FilteredUsers) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By User (Waiting Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.UserName)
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");

            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }

        public async Task<MemoryStream> GetExcelByUserWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            var report = await GetQueueReportByUserWithServingTimeAsync(startDate, endDate, userGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "User", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Users", report.FilteredUsers) };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By User (Serving Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.UserName)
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");


            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;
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

        public async Task<MemoryStream> GetExcelByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate)
        {
            var report = await GetQueueReportByDateWithWaitingTimeAsync(startDate, endDate);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Date", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> {  };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Date (Waiting Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.Date.ToString("dd/MM/yyyy"))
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");

            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }

        public async Task<MemoryStream> GetExcelByDateWithServingTimeAsync(DateTime startDate, DateTime endDate)
        {
            var report = await GetQueueReportByDateWithServingTimeAsync(startDate, endDate);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Date", "<10 mins", ">=10, <20 mins", ">=20, <30 mins", ">=30, <40 mins", ">=40, <50 mins", ">=50, <60 mins", ">=60 mins", "Count", "Avg", "Min", "Max" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> {  };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Date (Serving Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.Date.ToString("dd/MM/yyyy"))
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

            dataCell.SetValue("")
                .CellRight().SetValue($"{report.LessThanTenMinsTotalCount}({report.LessThanTenMinsPercent}%) ")
                .CellRight().SetValue($"{report.TenToTwentyMinsTotalCount}({report.TenToTwentyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TwentyToThirtyMinsTotalCount}({report.TwentyToThirtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.ThirtyToFortyMinsTotalCount}({report.ThirtyToFortyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FortyToFiftyMinsTotalCount}({report.FortyToFiftyMinsPercent}%) ")
                .CellRight().SetValue($"{report.FiftyToSixtyMinsTotalCount}({report.FiftyToSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.MoreThanSixtyMinsTotalCount}({report.MoreThanSixtyMinsPercent}%) ")
                .CellRight().SetValue($"{report.TotalCount}");


            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;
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
