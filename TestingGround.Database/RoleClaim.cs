using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace TestingGround.Database;

[Table("RoleClaims")]
public partial class RoleClaim
{
    [Key, Required]
    public int Id { get; set; }

    public string? ClaimType { get; set; } = string.Empty;

    public string? ClaimValue { get; set; } = string.Empty;


    [Required, ForeignKey(nameof(Role))]
    public int RoleId { get; set; }

    public virtual Claim ToClaim()
    {
        return new Claim(ClaimType!, ClaimValue!);
    }
    public virtual void InitializeFromClaim(Claim? other)
    {
        ClaimType = other?.Type;
        ClaimValue = other?.Value;
    }

    public virtual Role Role { get; set; }
}
