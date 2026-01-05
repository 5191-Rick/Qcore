using QCore.QM.DTO.DataModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DTO.Identity
{
    public class UserDto
    {
        public required string Username { get; set; } 
        public required string DisplayName { get; set; } 

        public required Guid Guid { get; set; }

        public required bool IsSuperAdmin { get; set; }

        public List<QCoreModuleDto> MappedModulesList { get; set; } = null!;
    }
}
