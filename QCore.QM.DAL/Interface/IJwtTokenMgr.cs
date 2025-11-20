using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO;

namespace QCore.QM.DAL.Interface
{
    public interface IJwtTokenMgr
    {
        public Task<String> CreateJwtTokenAsync(IEnumerable<Tuple<String, String>> customClaims, NodaTime.Duration expirationTime);
        public Task<IDictionary<string, Object>> VerifyJwtTokenAsync(string jwtToken);
    }
}
