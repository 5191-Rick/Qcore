using AutoMapper;
using EMS.API.Hubs.IHubs;
using EMS.API.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QCore;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.ComponentModel.DataAnnotations;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.Infrastructure.Filters;


namespace QCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class MediaController : ControllerBase
    {
        private readonly IQCoreMediaMgr _mediaMgr;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IQCoreUserMgr _userMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly IJwtTokenMgr _jwtTokenMgr;
        private readonly INodaClock _clock;
        private readonly IHubContext<DisplayHub, IDisplayHub> _hubContext;

        public MediaController(IQCoreMediaMgr mediaMgr, IMapper mapper, INodaClock clock, IQCoreAuditMgr auditMgr, IJwtTokenMgr jwtTokenMgr,
            IWebHostEnvironment environment, IConfiguration configuration, IHubContext<DisplayHub, IDisplayHub> hubContext, IQCoreUserMgr userMgr)
        {
            _mediaMgr = mediaMgr;
            _mapper = mapper;
            _environment = environment;
            _configuration = configuration;
            _hubContext = hubContext;
            _userMgr = userMgr;
            _jwtTokenMgr = jwtTokenMgr;
            _auditMgr = auditMgr;
            _clock = clock;
        }

        [HttpPost("UploadMedia")]
        [AllowAnonymous]
        [RequestSizeLimit(2000 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 2000 * 1024 * 1024)] //2GB
        public async Task<QCoreMediaUploadResultDto> UploadMedia([Required] List<IFormFile> files)
        {
            var uploadDto = new QCoreMediaUploadDto { Files = files };
            var result = await _mediaMgr.UploadMediaAsync(uploadDto);

            if (result.Success)
            {
                var mediaUrls = result.UploadedMedia.Select(v => v.FullUrl).ToList();
                await _hubContext.Clients.All.MediaUpdated(mediaUrls);
            }

            return result;
        }

        [HttpDelete("DeleteMedia/{mediaGuid:guid}")]
        [AllowAnonymous]
        public async Task<QCoreMediaDeleteResultDto> DeleteMedia([Required] Guid mediaGuid)
        {
            return await _mediaMgr.DeleteMediaAsync(new QCoreMediaDeleteDto { MediaGuid = mediaGuid });
        }



        [HttpGet("ListVideos")]
        [AllowAnonymous]
        public async Task<QCoreDisplayMediaListResultDto> ListVideos()
        {
            return await _mediaMgr.ListVideosAsync();
        }

        [HttpGet("ListImages")]
        [AllowAnonymous]
        public async Task<QCoreDisplayMediaListResultDto> ListImages()
        {
            return await _mediaMgr.ListImagesAsync();
        }

        [HttpGet("Media/{guid}")]
        public async Task<ActionResult> Media(Guid guid)
        {
            var mediaData = await _mediaMgr.GetMediaAsync(guid);
            var name = mediaData.Filename;
            Byte[] b;
            b = await System.IO.File.ReadAllBytesAsync(GetImagePath(name));
            string type = "";
            switch(mediaData.MediaTypeId)
            {
                case (int)MediaTypeEnum.Video:
                    type = "video/mp4";
                    break;
                case (int)MediaTypeEnum.Image:
                    type = "image/jpeg";
                    break;
                default:
                    type = "application/octet-stream";
                    break;
            }
            return File(b, type);
        }


        [NonAction]
        private string GetImagePath(string filename)
        {
            return Path.Combine(_configuration.GetValue<String>("Media:PhysicalPath"), filename);
        }

        [NonAction]
        private async Task<User> GetContextUser()
        {
            var claims = HttpContext?.User?.Claims;
            if (claims == null)
                throw new ArgumentException("Claims is null!", nameof(claims));

            var idClaim = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (idClaim == null)
                throw new ArgumentException("Claims do not contain User Id!", nameof(claims));

            int id = int.Parse(idClaim.Value);
            return await _userMgr.GetAsync(id);
        }
    }
}