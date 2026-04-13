using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using QCore.QM.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QCore.QM.Database;

[Table("Users")]
public partial class User: IdentityUser<int>
{
    [Required]
    public Guid Guid { get; set; }
    public string DisplayName { get; set; } = null!;

    public bool IsDeleted { get; set; }
    public bool IsSuperAdmin { get; set; }

    public Instant CreatedTimeUTC { get; set; }

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>(); 
    public virtual ICollection<WebAudit> WebAudits { get; set; } = new List<WebAudit>(); 
    public virtual ICollection<Module> Modules { get; set; } = new List<Module>(); 
    public virtual ICollection<QueueRemark> QueueRemarks { get; set; } = new List<QueueRemark>();
}
