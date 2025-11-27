using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.Audit
{
    public class AuditDto
    {
        public int Id { get; set; }

        public DateTime Timestamp { get; set; }

        public string Description { get; set; } = null!;

        public int UserId { get; set; }

        public int ActivityTypeId { get; set; }

        public int? ModuleId { get; set; }

        public string UserName { get; set; } = null!;
        public string ActivityName { get; set; } = null!;
        public string ModuleName { get; set; } = null!;
    }
}
