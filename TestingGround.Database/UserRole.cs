using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestingGround.Database;

[Table("UserRoleMapping")]
public partial class UserRole
{
    [Key, Required, ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [Key, Required, ForeignKey(nameof(Role))]
    public int RoleId { get; set; }
}
