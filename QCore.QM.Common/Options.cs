using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.Common.QM.Options
{
    public class MediaOptions
    {
        public string PhysicalPath { get; set; } = default!;
        public string RequestPath { get; set; } = default!;
        public string BaseUrl { get; set; } = default!;
        public int MaxVideoFilesToKeep { get; set; }
        public string GetMediaUrl(string fileName)
        {
            return $"{BaseUrl.TrimEnd('/')}{RequestPath.TrimEnd('/')}/{fileName}";
        }
    }

}
