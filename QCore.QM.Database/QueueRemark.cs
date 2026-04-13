using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class QueueRemark
{
    public long Id { get; set; }
    public Instant TimestampUTC { get; set; }
    public string Content { get; set; } = null!;
    public long QueueId { get; set; }
    public int? UserId { get; set; }

    public virtual Queue Queue { get; set; } = null!;
    public virtual User? User { get; set; } = null!;
}
