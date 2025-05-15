using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QCoreQueue
{
    [Key]
    public long Id { get; set; }

    [Required]
    [DefaultValue("NewID()")]
    public Guid Guid { get; set; }


    [Required]
    [MaxLength(20),MinLength(4)]
    public string QueueNumber { get; set; } = null!;

    [Required]
    public Instant CreateTimeUTC { get; set; }

    public Instant? ServingTimeUTC { get; set; }

    public Instant? EndTimeUTC { get; set; }

    public long? PrevQueueId { get; set; }

    [Required]
    public int StatusId { get; set; }

    public virtual ICollection<QCoreQueue> InversePrevQueue { get; set; } = new List<QCoreQueue>();

    public virtual QCoreQueue? PrevQueue { get; set; }

    public virtual QCoreQueueStatus Status { get; set; } = null!;
}
