using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class WebAudit: AuditBase
{
    public int ModuleId { get; set; }
    public int? UserId { get; set; }
    public virtual Module Module { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
