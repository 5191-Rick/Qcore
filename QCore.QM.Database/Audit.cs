using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Audit
{
    public int Id { get; set; }
    public Instant TimpstampUTC { get; set; }
    public string Description { get; set; } = null!;
    public int ModuleId { get; set; }
    public int AuditTypeId { get; set; }
    public int? UserId { get; set; }
    public virtual ICollection<QueueStatus> QueueStatuses { get; set; } = new List<QueueStatus>();

}
