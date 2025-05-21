using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreQueueStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsDeleted { get; set; } 

    public virtual ICollection<QCoreQueue> Queues { get; set; } = new List<QCoreQueue>();
}
