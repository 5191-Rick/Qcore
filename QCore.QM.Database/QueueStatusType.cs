using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QueueStatusType
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public virtual ICollection<QueueStatus> QueueStatuses { get; set; } = new List<QueueStatus>();
}
