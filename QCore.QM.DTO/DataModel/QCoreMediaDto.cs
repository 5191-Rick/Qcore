using Microsoft.AspNetCore.Http;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreMediaUploadDto
    {
        public List<IFormFile> Files { get; set; } = null!;
    }

    public class QCoreMediaUploadResultDto
    {
        public bool Success { get; set; }
        public List<QCoreMediaInfoDto> UploadedMedia { get; set; } = new();
        public string? Message { get; set; }
        public string? Error { get; set; }
    }

    public class QCoreMediaDeleteDto
    {
        public Guid MediaGuid { get; set; }
    }

    public class QCoreMediaDeleteResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
    }

    public class QCoreCurrentMediaDto
    {
        public bool Success { get; set; }
        public bool IsVideo { get; set; }
        public bool IsImages { get; set; }
        public List<QCoreMediaInfoDto> MediaList { get; set; } = new();
    }

    public class QCoreDisplayMediaListResultDto
    {
        public bool Success { get; set; }
        public List<QCoreMediaInfoDto> Files { get; set; } = new();
        public int MaxMediaAllowed { get; set; }
        public bool IsAtLimit { get; set; }
        public string? Error { get; set; }
    }

    public class QCoreMediaInfoDto
    {
        public Guid Guid { get; set; }
        public string Filename { get; set; } = string.Empty;
        public long Size { get; set; }
        public string UploadTime { get; set; } = string.Empty;
        public string WebPath { get; set; } = string.Empty;
        public string FullUrl { get; set; } = string.Empty;
        public int? Priority { get; set; }
    }

    public class QCoreMediaUpdateResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
    }
    public class QCoreMediaReorderDto
    {
        public List<Guid> MediaGuids { get; set; } = new();
    }

    public class QCoreMediaDisplayAssignVideoDto
    {
        public Guid VideoGuid { get; set; }
        public Guid DisplayGuid { get; set; }
    }

    public class QCoreMediaKioskAssignVideoDto
    {
        public Guid VideoGuid { get; set; }
        public Guid KioskGuid { get; set; }
    }

    public class QCoreMediaDisplayAssignImageDto
    {
        public List<Guid> ImageGuids { get; set; } = new();
        public Guid DisplayGuid { get; set; }
    }

    public class QCoreMediaKioskAssignImageDto
    {
        public List<Guid> ImageGuids { get; set; } = new();
        public Guid KioskGuid { get; set; }
    }

    public class QCoreMediaAssignDto
    {
        public List<Guid> MediaGuids { get; set; } = new();
    }

    public class QCoreMediaDto
    {
        public Guid Guid { get; set; }

        public string Filename { get; set; } = string.Empty;

        public long Filesize { get; set; }

        public string UploadTimestampUTC { get; set; } = string.Empty;

        public int Priority { get; set; }

        public int MediaTypeId { get; set; }
    }
}