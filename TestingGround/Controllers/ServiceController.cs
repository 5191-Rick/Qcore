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
    public class ServiceController : ControllerBase
    {
        private readonly QCoreContext _context;

        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IMapper _mapper;

        public ServiceController(QCoreContext context, IQCoreServiceMgr serviceMgr, IMapper mapper)
        {
            _context = context;
            _serviceMgr = serviceMgr;
            _mapper = mapper;
        }

        [HttpGet("Get/{guid}")]
        [Authorize]
        public async Task<QCoreServiceDto> Get(Guid guid)
        {
            QCoreService service = await _serviceMgr.GetAsync(guid);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            return dto;
        }


        [HttpGet("GetList")]
        [Authorize]
        public async Task<List<QCoreServiceDto>> GetList()
        {
            List<QCoreService> servicePoint = await _serviceMgr.GetListAsync();
            var dtoList = _mapper.Map<List<QCoreServiceDto>>(servicePoint);

            return dtoList;
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<QCoreServiceDto> Create(QCoreServiceCreateDto data)
        {
            QCoreService service = await _serviceMgr.CreateAsync(data);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            return dto;
        }

        [HttpPut("Edit")]
        [Authorize]
        public async Task<QCoreServiceDto> Edit([FromBody] QCoreServiceEditDto data)
        {
            QCoreService service = await _serviceMgr.EditAsync(data);
            var dto = _mapper.Map<QCoreServiceDto>(service);

            return dto;
        }

        [HttpDelete("Delete/{guid}")]
        [Authorize]
        public async Task<bool> Delete(Guid guid)
        {
            return await _serviceMgr.DeleteAsync(guid);
        }
    }
}

