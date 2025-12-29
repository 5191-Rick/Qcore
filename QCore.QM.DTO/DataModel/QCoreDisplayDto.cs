using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreDisplayDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<QCoreServicePointDto> MappedServicePoints { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Marquee { get; set; } = null!;
    }

    public class QCoreDisplayNoCodeDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public string Marquee { get; set; } = null!;
        public List<QCoreServicePointDto> MappedServicePoints { get; set; } = null!;
    }

    public class QCoreDisplayCreateDto
    {
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicePointsGuidList { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Marquee { get; set; } = null!;
    }
    public class QCoreDisplayEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicePointsGuidList { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Marquee { get; set; } = null!;
    }

    public class QCoreDisplayGenerateJwtDto
    {
        public string Code { get; set; } = null;
    }

    public class QCoreDisplayVideoUploadDto
    {
        public List <IFormFile> Files { get; set; } = null!;
    }

    public class QCoreDisplayVideoUploadResultDto
    {
        public bool Success { get; set; }
        public List<QCoreDisplayVideoInfoDto> UploadedVideos { get; set; } = new();
       
        public string? Message { get; set; }
        public string? Error { get; set; }
    }

    public class QCoreDisplayVideoDeleteDto
    {
        public string Filename { get; set; } = null!;
    }

    public class QCoreDisplayVideoDeleteResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; } 
        public string? Error { get; set; }
    }

    public class QCoreDisplayCurrentVideoDto
    {
        public bool Success { get; set; }
        public bool HasVideo { get; set; }
        public string? Filename { get; set; }
        public string? FullUrl { get; set; }
        public string? UploadTime { get; set; }
    }


    public class QCoreDisplayVideoListResultDto
    {
        public bool Success { get; set; }
        public List<QCoreDisplayVideoInfoDto> Files { get; set; } = new();
        public int MaxVideosAllowed { get; set; }
        public bool IsAtLimit { get; set; }
        public string? Error { get; set; }
    }

    public class QCoreDisplayVideoInfoDto
    {
        public string Filename { get; set; } = string.Empty;
        public long Size { get; set; }
        public string UploadTime { get; set; } = string.Empty;
        public string WebPath { get; set; } = string.Empty;
        public string FullUrl { get; set; } = string.Empty;
    }


}
