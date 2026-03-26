using System;
using System.Linq;
using System.Threading.Tasks;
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
        private readonly INodaClock _clock;

        public QCoreReportMgr(QCoreContext context, 
                              ILogger<QCoreReportMgr> logger, 
                              IQCoreServiceMgr serviceMgr, 
                              IQCoreServicePointMgr servicePointMgr, 
                              INodaClock clock,
                              IQCoreUserMgr userMgr)
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _servicePointMgr = servicePointMgr;
            _userMgr = userMgr;
            _clock = clock;
        }

        public async Task<QueueAuditReportDto> GetQueueAuditReportAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForReport(startDate, endDate);

            LocalDateTime localStart = LocalDateTime.FromDateTime(startDate);
            LocalDateTime localEnd = LocalDateTime.FromDateTime(endDate).PlusDays(1);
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

            var dto = MapToQueueAuditListDto(queues);
            report.FillReport(startDate, endDate, dto);

            return report;
        }

        public async Task<AppointmentReportDto> GetAppointmentReportAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList, string contactFilter)
        {
            ValidateDatesForReport(startDate, endDate);
            await ValidateServiceFilter(serviceGuidsList);

            LocalDateTime localStart = LocalDateTime.FromDateTime(startDate);
            LocalDateTime localEnd = LocalDateTime.FromDateTime(endDate).PlusDays(1);
            var startUtc = _clock.ToInstant(localStart);
            var endUtc= _clock.ToInstant(localEnd);

            AppointmentReportDto report = new AppointmentReportDto();
            var query = _context.Appointments
                                            .Include(a => a.Queue)
                                            .Include(a => a.Service)
                                            .Where(a => a.TimeslotUTC >= startUtc && a.TimeslotUTC < endUtc);

            if(!contactFilter.IsNullOrEmpty())
            {
                query = query.Where(a => a.ClientContact.Contains(contactFilter));
            }

            if(serviceGuidsList != null && serviceGuidsList.Count > 0)
            {
                query = query.Where(a => serviceGuidsList.Contains(a.Service.Guid));
            }


            var appts = await query.ToListAsync();

            var dto = MapToAppointmentListDto(appts);
            report.FillReport(startDate, endDate, dto);

            return report;
        }

        private List<QueueAuditReportQueueDto> MapToQueueAuditListDto(List<Queue> queues)
        {
            List<QueueAuditReportQueueDto> list = new List<QueueAuditReportQueueDto>();
            foreach (var q in queues)
            {
                QueueAuditReportQueueDto dto = new QueueAuditReportQueueDto
                {
                    Remarks = q.Remarks,
                    QueueNumber = q.QueueNumber,
                };

                dto.Journeys = new List<QueueAuditReportQueueJourneyDto>();

                foreach (var j in q.QueueJourneys.OrderBy(qj => qj.TimestampUTC))
                {
                    dto.Journeys.Add(new QueueAuditReportQueueJourneyDto
                    {
                        Action = j.QueueJourneyAction.Name,
                        Status = j.Status.Name,
                        Timestamp = ToLocalTime(j.TimestampUTC, _clock).GetValueOrDefault(),
                        Service = j.Service.Name,
                        User = j.User?.UserName ?? "-",
                        ServicePoint = j.ServicePoint?.Name ?? "-",
                    });
                }

                list.Add(dto);
            }
            return list;
        }

        private List<AppointmentReportAppointmentDto> MapToAppointmentListDto(List<Appointment> appts)
        {
            List<AppointmentReportAppointmentDto> list = new List<AppointmentReportAppointmentDto>();
            foreach (var a in appts)
            {
                AppointmentReportAppointmentDto dto = new AppointmentReportAppointmentDto
                {
                    Contact = a.ClientContact,
                    ServiceName = a.Service.Name,
                    Timeslot = ToLocalTime(a.TimeslotUTC, _clock).GetValueOrDefault(),
                    CreatedTimestamp = ToLocalTime(a.CreateTimestampUTC, _clock).GetValueOrDefault(),
                    IsCanceled = a.IsCanceled,
                    CanceledTimestamp = ToLocalTime(a.CanceledTimestampUTC, _clock),
                    IsCheckedIn = a.IsCheckedIn,
                    CheckInTimestamp = ToLocalTime(a.CheckinTimestampUTC, _clock),
                    QueueNumber = a.Queue?.QueueNumber,
                };

                list.Add(dto);
            }
            return list;
        }


        public async Task<MemoryStream> GetExcelAuditReportAsync(DateTime startDate, DateTime endDate)
        {
            const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

            var report = await GetQueueAuditReportAsync(startDate, endDate);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Queue Number", "Remarks", "Action", "Timestamp", "Status", "Service", "User", "Service Point" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> {  };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Audit Report", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                var rowsNum = data.Journeys.Count();

                worksheet.AsRange().Range(dataCell, dataCell.CellBelow(rowsNum - 1)).Merge();
                worksheet.AsRange().Range(dataCell.CellRight(), dataCell.CellRight().CellBelow(rowsNum - 1)).Merge();

                dataCell = dataCell.SetValue(data.QueueNumber)
                    .CellRight().SetValue(data.Remarks);

                var journeyCell = dataCell.CellRight();
                foreach (var journey in data.Journeys)
                {
                    //journeyCell.SetValue(journey.Action)
                    //    .CellRight().SetValue(journey.Timestamp)
                    //    .CellRight().SetValue(journey.Status)
                    //    .CellRight().SetValue(journey.Service)
                    //    .CellRight().SetValue(journey.User)
                    //    .CellRight().SetValue(journey.ServicePoint);
                    // Action
                    journeyCell.SetValue(journey.Action);

                    var ts_no_miliseconds = journey.Timestamp;

                    // truncate milliseconds (NOT round) to be same as UI value.
                    //excel time always +1 second after rounded. so remove milliseconds value.
                    ts_no_miliseconds = new DateTime(
                        ts_no_miliseconds.Year,
                        ts_no_miliseconds.Month,
                        ts_no_miliseconds.Day,
                        ts_no_miliseconds.Hour,
                        ts_no_miliseconds.Minute,
                        ts_no_miliseconds.Second
                    );

                    // Timestamp with format
                    var timestampCell = journeyCell.CellRight();
                    timestampCell.SetValue(ts_no_miliseconds);
                    timestampCell.Style.DateFormat.Format = DateTimeFormat;

                    // Other fields
                    timestampCell
                        .CellRight().SetValue(journey.Status)
                        .CellRight().SetValue(journey.Service)
                        .CellRight().SetValue(journey.User)
                        .CellRight().SetValue(journey.ServicePoint);

                    journeyCell = journeyCell.CellBelow();
                }

                dataCell = journeyCell.WorksheetRow().FirstCell();
            }

            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }

        public async Task<MemoryStream> GetExcelAppointmentReportAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList, string contactFilter )
        {
            const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            var report = await GetAppointmentReportAsync(startDate, endDate, serviceGuidsList, contactFilter);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Appointment Report");

            var headers = new List<string> { "Service", "Contact", "Timeslot", "Created At", "Is Checked In", "Check in Time", "Queue Number", "Is Canceled", "Canceled Time" };

            var serviceNameList = new List<string>();

            var serviceList = (await ValidateServiceFilter(serviceGuidsList)).Select(s => s.Name);
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> { new Tuple<string, string>("Services Guids", 
                                                                                                                        !serviceList.IsNullOrEmpty() ? string.Join(",", serviceList) : "-"), 
                                                                                         new Tuple<string, string>("Contact Filter", 
                                                                                                                        !contactFilter.IsNullOrEmpty() ? contactFilter : "-") };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Appointment Report", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                var cell = dataCell;

                //ServiceName
                cell.SetValue(data.ServiceName);
                cell = cell.CellRight();

                //Contact
                cell.SetValue(data.Contact);
                cell = cell.CellRight();

                //dataCell.SetValue(data.ServiceName)
                //    .CellRight().SetValue(data.Contact);

                //TimeSlot
                var timeslot = data.Timeslot;
                timeslot = new DateTime(timeslot.Year, timeslot.Month, timeslot.Day, timeslot.Hour, timeslot.Minute, timeslot.Second);//remove ms

                cell.SetValue(timeslot);
                cell.Style.DateFormat.Format = DateTimeFormat;
                cell = cell.CellRight();

                //CreatedTimestamp
                var created = data.CreatedTimestamp;
                created = new DateTime(created.Year, created.Month, created.Day, created.Hour, created.Minute, created.Second);//remove ms

                cell.SetValue(created);
                cell.Style.DateFormat.Format = DateTimeFormat;
                cell = cell.CellRight();

                // IsCheckedIn
                cell.SetValue(data.IsCheckedIn ? "Yes" : "No");
                cell = cell.CellRight();

                if (data.CheckInTimestamp != null)
                {
                    var ts = data.CheckInTimestamp.Value;
                    ts = new DateTime(ts.Year, ts.Month, ts.Day, ts.Hour, ts.Minute, ts.Second);// remove milisecond. to avoid +1 second issue.

                    cell.SetValue(ts);
                    cell.Style.DateFormat.Format = DateTimeFormat;
                }
                else
                {
                    cell.SetValue("-");
                }
                cell = cell.CellRight();

                //QueueNumber
                cell.SetValue(data.QueueNumber ?? "-");
                cell = cell.CellRight();

                //IsCanceled
                cell.SetValue(data.IsCanceled ? "Yes" : "No");
                cell = cell.CellRight();

                //Canceled Timestamp 
                if(data.CanceledTimestamp!=null)
                {
                    var ts = data.CanceledTimestamp.Value;
                    ts = new DateTime(ts.Year, ts.Month, ts.Day, ts.Hour, ts.Minute, ts.Second); // remove ms

                    cell.SetValue(ts);
                    cell.Style.DateFormat.Format = DateTimeFormat;
                }
                else
                {
                    cell.SetValue("-");
                }

                dataCell = dataCell.WorksheetRow().RowBelow().FirstCell();
            }

            worksheet.Columns().AdjustToContents();

            MemoryStream fs = new MemoryStream();
            workbook.SaveAs(fs);
            fs.Position = 0;
            return fs;

        }


        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var services = await ValidateServiceFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceDto report = new QueueReportByServiceDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceInnerValue>($@"CALL queue_report_by_service_with_waiting_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.WaitingTime, startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var services = await ValidateServiceFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServiceDto report = new QueueReportByServiceDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServiceInnerValue>($@"CALL queue_report_by_service_with_serving_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.ServingTime, startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<MemoryStream> GetExcelByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            var report = await GetQueueReportByServiceWithWaitingTimeAsync(startDate, endDate, serviceGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Service", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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

            var headers = new List<string> { "Service", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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
            //filterCell = filterCell.SetValue($"{startDate.ToString("dd/MM/yyyy")} - {endDate.ToString("dd/MM/yyyy")}");
            filterCell = filterCell.SetValue($"{startDate.ToString("yyyy-MM-dd")} - {endDate.ToString("yyyy-MM-dd")}");
            foreach (var extraFilter in extraFilterList)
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

        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var servicePoints = await ValidateServicePointFilter(servicePointGuidsList);

            string servicePointFilter = Newtonsoft.Json.JsonConvert.SerializeObject(servicePointGuidsList);

            QueueReportByServicePointDto report = new QueueReportByServicePointDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServicePointInnerValue>($@"CALL queue_report_by_servicepoint_with_waiting_time_sp({startDate}, {endDate}, {servicePointFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.WaitingTime, startDate, endDate, servicePoints.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var services = await ValidateServicePointFilter(serviceGuidsList);

            string serviceFilter = Newtonsoft.Json.JsonConvert.SerializeObject(serviceGuidsList);

            QueueReportByServicePointDto report = new QueueReportByServicePointDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByServicePointInnerValue>($@"CALL queue_report_by_servicepoint_with_serving_time_sp({startDate}, {endDate}, {serviceFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.ServingTime, startDate, endDate, services.Select(x => x.Name).ToList(), dataset);

            return report;
        }

        public async Task<MemoryStream> GetExcelByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList)
        {
            var report = await GetQueueReportByServicePointWithWaitingTimeAsync(startDate, endDate, servicePointGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Service Point", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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

            var headers = new List<string> { "Service Point", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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

        public async Task<QueueReportByUserDto> GetQueueReportByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var users = await ValidateUserFilter(userGuidsList);

            string userFilter = Newtonsoft.Json.JsonConvert.SerializeObject(userGuidsList);

            QueueReportByUserDto report = new QueueReportByUserDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByUserInnerValue>($@"CALL queue_report_by_user_with_waiting_time_sp({startDate}, {endDate}, {userFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.WaitingTime, startDate, endDate, users.Select(x => x.DisplayName).ToList(), dataset);

            return report;
        }

        public async Task<QueueReportByUserDto> GetQueueReportByUserWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            ValidateDatesForReport(startDate, endDate);
            var users = await ValidateUserFilter(userGuidsList);

            string userFilter = Newtonsoft.Json.JsonConvert.SerializeObject(userGuidsList);

            QueueReportByUserDto report = new QueueReportByUserDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByUserInnerValue>($@"CALL queue_report_by_user_with_serving_time_sp({startDate}, {endDate}, {userFilter})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.ServingTime, startDate, endDate, users.Select(x => x.DisplayName).ToList(), dataset);

            return report;
        }


        public async Task<MemoryStream> GetExcelByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList)
        {
            var report = await GetQueueReportByUserWithWaitingTimeAsync(startDate, endDate, userGuidsList);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "User", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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

            var headers = new List<string> { "User", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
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

        public async Task<QueueReportByDateDto> GetQueueReportByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForReport(startDate, endDate);

            QueueReportByDateDto report = new QueueReportByDateDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByDateInnerValue>($@"CALL queue_report_by_date_with_waiting_time_sp({startDate}, {endDate})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.WaitingTime, startDate, endDate, dataset);

            return report;
        }

        public async Task<QueueReportByDateDto> GetQueueReportByDateWithServingTimeAsync(DateTime startDate, DateTime endDate)
        {
            ValidateDatesForReport(startDate, endDate);

            QueueReportByDateDto report = new QueueReportByDateDto();
            var dataset = await _context.Database.SqlQuery<QueueReportByDateInnerValue>($@"CALL queue_report_by_date_with_serving_time_sp({startDate}, {endDate})").ToListAsync();

            report.FillReport(QueueReportTypeEnum.ServingTime, startDate, endDate, dataset);

            return report;
        }

        public async Task<MemoryStream> GetExcelByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate)
        {
            const string DateFormat = "yyyy-MM-dd";

            var report = await GetQueueReportByDateWithWaitingTimeAsync(startDate, endDate);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Date", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> {  };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Date (Waiting Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.Date);
                dataCell.Style.DateFormat.Format =DateFormat;
                //dataCell.SetValue(data.Date.ToString("dd/MM/yyyy"))
                //dataCell.SetValue(data.Date.ToString("yyyy-MM-dd"))
                dataCell.CellRight().SetValue(data.LessThanTenMinsCount)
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
            const string DateFormat = "yyyy-MM-dd";
            var report = await GetQueueReportByDateWithServingTimeAsync(startDate, endDate);

            XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Queue Report");

            var headers = new List<string> { "Date", "<10 mins", "10-20 mins", "20-30 mins", "30-40 mins", "40-50 mins", "50-60 mins", ">60 mins", "Count", "Avg Time", "Min Time", "Max Time" };
            List<Tuple<string, string>> extraFilters = new List<Tuple<string, string>> {  };
            var headerCell = FillQueueReportExcelHeaders(worksheet, "Queue Report By Date (Serving Time)", headers, report.StartDate, report.EndDate, extraFilters);

            //Fill data
            var dataCell = headerCell.WorksheetRow().RowBelow().FirstCell();

            foreach (var data in report.List)
            {
                dataCell.SetValue(data.Date);
                dataCell.Style.DateFormat.Format = DateFormat;
                dataCell.CellRight().SetValue(data.LessThanTenMinsCount)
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


        private void ValidateDatesForReport(DateTime startDate, DateTime endDate)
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

        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }

    }
}
