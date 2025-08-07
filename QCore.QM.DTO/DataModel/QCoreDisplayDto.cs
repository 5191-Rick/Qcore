using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreDisplayDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<QCoreServicePointDto> MappedServicePoints { get; set; } = null!;
    }

    public class QCoreDisplayCreateDto
    {
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicePointsGuidList { get; set; } = null!;
    }
    public class QCoreDisplayEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicePointsGuidList { get; set; } = null!;
    }
}
