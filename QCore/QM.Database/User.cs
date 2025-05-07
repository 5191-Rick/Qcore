using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace QCore.QM.Database
{
    public class User : IdentityUser
    {
        public string Name { get; set; } = null!;

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;



        //public string isDeleted { get; set; } = null!;
        //public string Password { get; set; } = null!;

        //public string PasswordSalt { get; set; } = null!;

        //public string Email { get; set; } = null!;



      //  public virtual ICollection<UserRoleMapper> UserRoleMappers { get; set; } = new List<UserRoleMapper>();
    }
}
