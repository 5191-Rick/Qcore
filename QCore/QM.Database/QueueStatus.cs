using System;
using System.Collections.Generic;

namespace QCore.QM.Database;

public partial class QueueStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Queue> Queues { get; set; } = new List<Queue>();
}
