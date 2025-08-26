using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QueueStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int QueueStatusTypeId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual QueueStatusType QueueStatusType { get; set; } = null!;
    public virtual ICollection<Queue> Queues { get; set; } = new List<Queue>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>();
}
