using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO;
using TestingGround.Database;

namespace TestingGround.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisplayController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreDisplayMgr _displayMgr;
        private readonly IMapper _mapper;


        public DisplayController(QCoreContext context, IQCoreDisplayMgr displayMgr, IMapper mapper)
        {
            _context = context;
            _displayMgr = displayMgr;
            _mapper = mapper;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreDisplayDto> Get(Guid guid)
        {
            QCoreDisplay display = await _displayMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreDisplayDto>(display);

            return dto;
        }

        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreDisplayDto>> GetList()
        {
            List<QCoreDisplay> displays = await _displayMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreDisplayDto>>(displays);

            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<QCoreDisplayDto> Create(QCoreDisplayCreateDto data)
        {
            QCoreDisplay display = await _displayMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<QCoreDisplayDto> Edit([FromBody] QCoreDisplayEditDto data)
        {
            QCoreDisplay display = await _displayMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreDisplayDto>(display);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            return await _displayMgr.DeleteAsync(guid);
        }

        [HttpGet("GetQueues")]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetQueues(Guid guid)
        {
            var queues = await _displayMgr.GetQueuesAsync(guid);

            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }

        [HttpGet("GetMissedQueues")]
        [Authorize]
        public async Task<List<QCoreQueueDto>> GetMissedQueues(Guid guid)
        {
            var queues = await _displayMgr.GetMissedQueuesAsync(guid);

            return _mapper.Map<List<QCoreQueueDto>>(queues);
        }
    }
}

