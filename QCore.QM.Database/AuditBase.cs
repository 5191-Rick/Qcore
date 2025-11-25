using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public abstract class AuditBase
{
    public int Id { get; set; }
    public Instant TimestampUTC { get; set; }
    public string Description { get; set; } = null!;
    public int AuditTypeId { get; set; }
    public virtual AuditType AuditType { get; set; } = null!;
}
