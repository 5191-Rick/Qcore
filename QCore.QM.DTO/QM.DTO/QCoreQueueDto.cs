using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO
{
    public class QCoreQueueDto
    {
        public Guid Guid { get; set; }

        public string QueueNumber { get; set; } = null!;

        public DateTime CreateTime { get; set; }

        public DateTime? ServingTime { get; set; }

        public DateTime? EndTime { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public string? ServicePointGuid { get; set; }

        public string? ServicePointName { get; set; } = null!;
        public QCoreServiceCompactDto Service { get; set; } = null!;
    }
}
