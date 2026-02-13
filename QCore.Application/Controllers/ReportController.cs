using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;
using System.Security.Claims;
using QCore.QM.DTO.DataModel;
using AutoMapper;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;
using QCore.Infrastructure.Filters;
using QCore.QM.Common;

namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [RequireModulePermissionFilter(ModulePermission = ModuleEnum.Report)]
    [ApiController]
    [Produces("application/json")]
    public class ReportController : ControllerBase
    {
        private readonly ILogger<ReportController> _logger;
        private readonly IQCoreReportMgr _reportMgr;
        private readonly IMapper _mapper;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreServicePointMgr _servicePointMgr;
       
        public ReportController(IQCoreReportMgr reportMgr, ILogger<ReportController> logger, IMapper mapper, IQCoreUserMgr userMgr, IQCoreServiceMgr serviceMgr, IQCoreServicePointMgr servicePointMgr)
        {
            _logger = logger;
            _reportMgr = reportMgr;
            _mapper = mapper;
            _userMgr = userMgr;
            _serviceMgr = serviceMgr;
            _servicePointMgr = servicePointMgr;
        }

        [HttpGet("GetUserList")]
        public async Task<List<UserDto>> GetUserList()
        {
            List<User> users = await _userMgr.GetListAsync();
            var dtoList = _mapper.Map<List<UserDto>>(users);

            return dtoList;
        }

        [HttpGet("GetServiceList")]
        public async Task<List<QCoreServiceDto>> GetServiceList()
        {
            List<Service> services = await _serviceMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServiceDto>>(services);

            return dtoList;
        }

        [HttpGet("GetServicePointList")]
        public async Task<List<QCoreServicePointDto>> GetServicePointList()
        {
            List<ServicePoint> servicePoints = await _servicePointMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServicePointDto>>(servicePoints);

            return dtoList;
        }



        [HttpPost("GetQueueAuditReport")]
        public async Task<QueueAuditReportDto> GetQueueAuditReport(QueueReportAuditReportInput input)
        {
            var report = await _reportMgr.GetQueueAuditReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            return report;
        }

        [HttpPost("GetAppointmentReport")]
        public async Task<AppointmentReportDto> GetAppointmentReport(AppointmentReportInput input)
        {
            var report = await _reportMgr.GetAppointmentReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList, input.ContactFilter);

            return report;
        }

        [HttpPost("GetQueueReportByServiceWithWaitingTime")]
        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithWaitingTime(QueueReportByServiceInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList);

            return report;
        }

        [HttpPost("GetQueueReportByServiceWithServingTime")]
        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithServingTime(QueueReportByServiceInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList);

            return report;
        }


        [HttpPost("GetQueueReportByServicePointWithWaitingTime")]
        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithWaitingTime(QueueReportByServicePointInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServicePointList);

            return report;
        }

        [HttpPost("GetQueueReportByServicePointWithServingTime")]
        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithServingTime(QueueReportByServicePointInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServicePointList);

            return report;
        }



        [HttpPost("GetQueueReportByUserWithWaitingTime")]
        public async Task<QueueReportByUserDto> GetQueueReportByUserWithWaitingTime(QueueReportByUserInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.UserList);

            return report;
        }

        [HttpPost("GetQueueReportByUserWithServingTime")]
        public async Task<QueueReportByUserDto> GetQueueReportByUserWithServingTime(QueueReportByUserInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.UserList);

            return report;
        }


        [HttpPost("GetQueueReportByDateWithWaitingTime")]
        public async Task<QueueReportByDateDto> GetQueueReportByDateWithWaitingTime(QueueReportByDateInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            return report;
        }

        [HttpPost("GetQueueReportByDateWithServingTime")]
        public async Task<QueueReportByDateDto> GetQueueReportByDateWithServingTime(QueueReportByDateInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            return report;
        }

        [HttpPost("GetExcelAuditReport")]
        public async Task<FileResult> GetExcelAuditReport(QueueReportAuditReportInput input)
        {
            var stream = await _reportMgr.GetExcelAuditReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueAuditReport{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelAppointmentReport")]
        public async Task<FileResult> GetExcelAppointmentReport(AppointmentReportInput input)
        {
            var stream = await _reportMgr.GetExcelAppointmentReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList, input.ContactFilter);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"AppointmentReport{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }



        [HttpPost("GetExcelByServiceWithWaitingTime")]
        public async Task<FileResult> GetExcelByServiceWithWaitingTime(QueueReportByServiceInput input)
        {
            var stream = await _reportMgr.GetExcelByServiceWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByService_WaitingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByServiceWithServingTime")]
        public async Task<FileResult> GetExcelByServiceWithServingTime(QueueReportByServiceInput input)
        {
            var stream = await _reportMgr.GetExcelByServiceWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServiceList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByService_ServingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByServicePointWithWaitingTime")]
        public async Task<FileResult> GetExcelByServicePointWithWaitingTime(QueueReportByServicePointInput input)
        {
            var stream = await _reportMgr.GetExcelByServicePointWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServicePointList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByServicePoint_WaitingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByServicePointWithServingTime")]
        public async Task<FileResult> GetExcelByServiceWithServingTime(QueueReportByServicePointInput input)
        {
            var stream = await _reportMgr.GetExcelByServicePointWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.ServicePointList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByServicePoint_ServingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByUserWithWaitingTime")]
        public async Task<FileResult> GetExcelByUserWithWaitingTime(QueueReportByUserInput input)
        {
            var stream = await _reportMgr.GetExcelByUserWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.UserList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByUser_WaitingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByUserWithServingTime")]
        public async Task<FileResult> GetExcelByUserWithServingTime(QueueReportByUserInput input)
        {
            var stream = await _reportMgr.GetExcelByUserWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue), input.UserList);

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByUser_ServingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByDateWithWaitingTime")]
        public async Task<FileResult> GetExcelByDateWithWaitingTime(QueueReportByDateInput input)
        {
            var stream = await _reportMgr.GetExcelByDateWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByDate_WaitingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }

        [HttpPost("GetExcelByDateWithServingTime")]
        public async Task<FileResult> GetExcelByDateWithServingTime(QueueReportByDateInput input)
        {
            var stream = await _reportMgr.GetExcelByDateWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MaxValue));

            const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = $"QueueReportByDate_ServingTime{AppendTodaysDate()}.xlsx";
            HttpContext.Response.ContentType = contentType;
            HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");

            var fileContentResult = new FileContentResult(stream.ToArray(), contentType)
            {
                FileDownloadName = fileName
            };

            return fileContentResult;
        }


        [NonAction]
        public string AppendTodaysDate()
        {
            var now = DateTime.Now;

            return "_" + now.Year.ToString() + now.Month.ToString().PadLeft(2, '0') + now.Day.ToString().PadLeft(2, '0');
        }

    }
}

