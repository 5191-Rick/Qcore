using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO
{
    public class LoginDto
    {
        //this is a input dto therefore it is okai to use it 
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
