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

        [HttpGet("GetBasicReport")]
        public async Task<List<QCoreQueueDto>> GetBasicReportAsync()
        {
            var list = await _reportMgr.GetQueueReportAsync(DateTime.Now, DateTime.Now, "");
            var dtos = _mapper.Map<List<QCoreQueueDto>>(list);

            return dtos;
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

    }
}

