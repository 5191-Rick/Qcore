using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class Module
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsAccessibleInPortal { get; set; } 
    public virtual ICollection<WebAudit> WebAudits { get; set; } = new List<WebAudit>();
    public virtual ICollection<User> Users { get; set; } = new List<User>(); 
}
