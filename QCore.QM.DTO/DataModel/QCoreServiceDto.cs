using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.DataModel
{
    public class QCoreServiceDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;

        public string? QueuePrefix { get; set; } = null!;

        public string? QueueStartRange { get; set; } = null!;

        public string? QueueEndRange { get; set; } = null!;
        public bool AllowAppointments { get; set; }
    }

    public class QCoreServiceCompactDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
    }

    public class QCoreServiceCompactForKioskDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
        public int NumberOfWaitingQueues { get; set; }
    }

    public class QCoreServiceWithPriorityDto
    {
        public Guid Guid { get; set; }

        public string Name { get; set; } = null!;
        public int Priority { get; set; }
    }


    public class QCoreServiceCreateDto
    {
        public string Name { get; set; } = null!;

        public string QueuePrefix { get; set; } = null!;
        public string QueueStartRange { get; set; } = null!;
        public string QueueEndRange { get; set; } = null!;
        public bool AllowAppointments { get; set; }
    }
    public class QCoreServiceEditDto
    {
        public Guid Guid { get; set; }
        public string Name { get; set; } = null!;
        public string QueuePrefix { get; set; } = null!;
        public string QueueStartRange { get; set; } = null!;
        public string QueueEndRange { get; set; } = null!;
        public bool AllowAppointments { get; set; }
    }

    public class QueueStatusDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int QueueStatusTypeId { get; set; }

        public bool IsDeleted { get; set; }

    }

}
