using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreKioskDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
        public List<QCoreServiceCompactForKioskDto> MappedServices { get; set; } = null!;
    }

    public class QCoreKioskServicesDto
    {
        public List<QCoreServiceCompactForKioskDto> MappedServices { get; set; } = null!;
    }

    public class QCoreKioskCreateDto
    {
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicesGuidList { get; set; } = null!;
    }
    public class QCoreKioskEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicesGuidList { get; set; } = null!;
    }

    public class QCoreQueuePositionDto
    {
        public string QueueNumber { get; set; } = null!;
        public int CurrentPosition { get; set; }
        public string Status { get; set; } = null!;
        public QCoreServiceCompactDto Service { get; set; } = null!;
        public DateTime RegisteredAt { get; set; }
    }

}
