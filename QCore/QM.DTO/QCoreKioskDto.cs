using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO
{
    public class QCoreKioskDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
        public List<QCoreServiceCompactDto> MappedServices { get; set; } = null!;
    }

    public class QCoreKioskCreateDto
    {
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicesList { get; set; } = null!;
    }
    public class QCoreKioskEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicesList { get; set; } = null!;
    }
}
