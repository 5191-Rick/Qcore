using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.Identity
{
    public class UserContextDto
    {
        public required string Username { get; init; } 

        public required Guid Guid { get; init; }
    }
}
