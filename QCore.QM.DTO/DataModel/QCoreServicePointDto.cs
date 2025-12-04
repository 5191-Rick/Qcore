using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreServicePointDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
        public List<QCoreServiceWithPriorityDto> MappedServices { get; set; } = null!;
    }

    public class QCoreServicePointCreateDto
    {
        public string Name { get; set; } = null!;
        public List<QCoreServicePointMappedServiceDto> MappedServicesList { get; set; } = null!;
    }
    public class QCoreServicePointEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<QCoreServicePointMappedServiceDto> MappedServicesList { get; set; } = null!;
    }

    public class QCoreServicePointMappedServiceDto
    {
        public Guid Guid { get; set; }
        public int Priority { get; set; }
    }


}
