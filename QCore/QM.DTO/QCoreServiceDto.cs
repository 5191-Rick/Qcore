using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO
{
    public class QCoreServiceDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;

        public string? QueuePrefix { get; set; } = null!;

        public string? QueueStartRange { get; set; } = null!;

        public string? QueueEndRange { get; set; } = null!;
    }

    public class QCoreServiceCompactDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
    }
    public class QCoreServiceCreateDto
    {
        public string Name { get; set; } = null!;
        public List<Guid> MappedServicesList { get; set; } = null!;

        public string? QueuePrefix { get; set; } = null!;

        public string? QueueStartRange { get; set; } = null!;

        public string? QueueEndRange { get; set; } = null!;
    }
    public class QCoreServiceEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public string? QueuePrefix { get; set; } = null!;

        public string? QueueStartRange { get; set; } = null!;

        public string? QueueEndRange { get; set; } = null!;
    }
}
