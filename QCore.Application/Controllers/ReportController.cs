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
    public class ReportController : ControllerBase
    {
        private readonly ILogger<ReportController> _logger;
        private readonly IQCoreReportMgr _reportMgr;
        private readonly IMapper _mapper;
       
        public ReportController(IQCoreReportMgr reportMgr, ILogger<ReportController> logger, IMapper mapper)
        {
            _logger = logger;
            _reportMgr = reportMgr;
            _mapper = mapper;
        }

        [HttpPost("GetQueueAuditReport")]
        public async Task<QueueAuditReportDto> GetQueueAuditReport(QueueReportAuditReportInput input)
        {
            var report = await _reportMgr.GetQueueAuditReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

            return report;
        }

        [HttpPost("GetQueueReportByServiceWithWaitingTime")]
        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithWaitingTime(QueueReportByServiceInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

            return report;
        }

        [HttpPost("GetQueueReportByServiceWithServingTime")]
        public async Task<QueueReportByServiceDto> GetQueueReportByServiceWithServingTime(QueueReportByServiceInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

            return report;
        }


        [HttpPost("GetQueueReportByServicePointWithWaitingTime")]
        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithWaitingTime(QueueReportByServicePointInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

            return report;
        }

        [HttpPost("GetQueueReportByServicePointWithServingTime")]
        public async Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithServingTime(QueueReportByServicePointInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

            return report;
        }



        [HttpPost("GetQueueReportByUserWithWaitingTime")]
        public async Task<QueueReportByUserDto> GetQueueReportByUserWithWaitingTime(QueueReportByUserInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

            return report;
        }

        [HttpPost("GetQueueReportByUserWithServingTime")]
        public async Task<QueueReportByUserDto> GetQueueReportByUserWithServingTime(QueueReportByUserInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

            return report;
        }


        [HttpPost("GetQueueReportByDateWithWaitingTime")]
        public async Task<QueueReportByDateDto> GetQueueReportByDateWithWaitingTime(QueueReportByDateInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

            return report;
        }

        [HttpPost("GetQueueReportByDateWithServingTime")]
        public async Task<QueueReportByDateDto> GetQueueReportByDateWithServingTime(QueueReportByDateInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

            return report;
        }

        [HttpPost("GetExcelAuditReport")]
        public async Task<FileResult> GetExcelAuditReport(QueueReportAuditReportInput input)
        {
            var stream = await _reportMgr.GetExcelAuditReportAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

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


        [HttpPost("GetExcelByServiceWithWaitingTime")]
        public async Task<FileResult> GetExcelByServiceWithWaitingTime(QueueReportByServiceInput input)
        {
            var stream = await _reportMgr.GetExcelByServiceWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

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
            var stream = await _reportMgr.GetExcelByServiceWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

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
            var stream = await _reportMgr.GetExcelByServicePointWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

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
            var stream = await _reportMgr.GetExcelByServicePointWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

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
            var stream = await _reportMgr.GetExcelByUserWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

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
            var stream = await _reportMgr.GetExcelByUserWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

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
            var stream = await _reportMgr.GetExcelByDateWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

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
            var stream = await _reportMgr.GetExcelByDateWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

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

