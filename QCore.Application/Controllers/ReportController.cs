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

namespace QCore.Controllers
{
    [Route("api/[controller]")]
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

        [HttpPost("GetQueueReportByServiceWithWaitingTime")]
        public async Task<QueueReportByServiceWithWaitingTimeDto> GetQueueReportByServiceWithWaitingTime(QueueReportByServiceWithWaitingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

            return report;
        }

        [HttpPost("GetQueueReportByServiceWithServingTime")]
        public async Task<QueueReportByServiceWithServingTimeDto> GetQueueReportByServiceWithServingTime(QueueReportByServiceWithServingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByServiceWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServiceList);

            return report;
        }

        [HttpPost("GetExcelByServiceWithWaitingTime")]
        public async Task<FileResult> GetExcelByServiceWithWaitingTime(QueueReportByServiceWithWaitingTimeInput input)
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

        [HttpPost("GetQueueReportByServicePointWithWaitingTime")]
        public async Task<QueueReportByServicePointWithWaitingTimeDto> GetQueueReportByServicePointWithWaitingTime(QueueReportByServicePointWithWaitingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

            return report;
        }

        [HttpPost("GetQueueReportByServicePointWithServingTime")]
        public async Task<QueueReportByServicePointWithServingTimeDto> GetQueueReportByServicePointWithServingTime(QueueReportByServicePointWithServingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByServicePointWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.ServicePointList);

            return report;
        }

        [HttpPost("GetQueueReportByUserWithWaitingTime")]
        public async Task<QueueReportByUserWithWaitingTimeDto> GetQueueReportByUserWithWaitingTime(QueueReportByUserWithWaitingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

            return report;
        }

        [HttpPost("GetQueueReportByUserWithServingTime")]
        public async Task<QueueReportByUserWithServingTimeDto> GetQueueReportByUserWithServingTime(QueueReportByUserWithServingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByUserWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue), input.UserList);

            return report;
        }

        [HttpPost("GetQueueReportByDateWithWaitingTime")]
        public async Task<QueueReportByDateWithWaitingTimeDto> GetQueueReportByDateWithWaitingTime(QueueReportByDateWithWaitingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithWaitingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

            return report;
        }

        [HttpPost("GetQueueReportByDateWithServingTime")]
        public async Task<QueueReportByDateWithServingTimeDto> GetQueueReportByDateWithServingTime(QueueReportByDateWithServingTimeInput input)
        {
            var report = await _reportMgr.GetQueueReportByDateWithServingTimeAsync(input.StartDate.ToDateTime(TimeOnly.MinValue), input.EndDate.ToDateTime(TimeOnly.MinValue));

            return report;
        }


        [NonAction]
        public string AppendTodaysDate()
        {
            var now = DateTime.Now;

            return "_" + now.Year.ToString() + now.Month.ToString().PadLeft(2, '0') + now.Day.ToString().PadLeft(2, '0');
        }

    }
}

