using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestingGround.Database;

[Table("Roles")]
public partial class Role
{
    [Key, Required]
    public int Id { get; set; }

    [Required]
    [DefaultValue("NewID()")]
    public Guid Guid { get; set; }


    [Required, MaxLength(256)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string NormalizedName { get; set; } = string.Empty;

    [Required]
    public virtual string? ConcurrencyStamp { get; set; }

    public virtual ICollection<User> Users { get; set; }
}
