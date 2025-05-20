using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO
{
    public class QCoreDisplayDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public List<QCoreQueueDto> DisplayQueues { get; set; } = null!;
        public List<QCoreServiceCompactDto> MappedServices { get; set; } = null!;
    }
}
