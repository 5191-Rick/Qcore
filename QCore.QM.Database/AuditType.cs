using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class AuditType
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public virtual ICollection<Audit> Audits { get; set; } = new List<Audit>();
}
