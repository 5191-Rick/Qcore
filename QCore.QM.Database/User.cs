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
public partial class User
{
    [Key, Required]
    public int Id { get; set; }

    [Required]
    [DefaultValue("NewID()")]
    public Guid Guid { get; set; }


    [Required, MaxLength(256)]
    public string UserName { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string NormalizedUserName { get; set; } = string.Empty;

    [Required, MaxLength(1024)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string NormalizedEmail { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }

    public Instant CreatedTimeUTC { get; set; }

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    public virtual ICollection<QueueJourney> QueueJourneys { get; set; } = new List<QueueJourney>(); 
    public virtual ICollection<WebAudit> WebAudits { get; set; } = new List<WebAudit>(); 
}
