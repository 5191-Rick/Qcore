using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreQueueStatus
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<QCoreQueue> Queues { get; set; } = new List<QCoreQueue>();
}
