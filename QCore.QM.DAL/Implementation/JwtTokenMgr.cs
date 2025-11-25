using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace QCore.QM.DAL.Implementation
{
    public class JwtTokenMgr : IJwtTokenMgr
    {
        private readonly ILogger<JwtTokenMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;

        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;
        private readonly byte[] _jwtKey;

        public JwtTokenMgr(ILogger<JwtTokenMgr> logger, IConfiguration configuration, INodaClock clock)
        {
            _logger = logger;
            _clock = clock;
            _configuration = configuration;

            _jwtIssuer = _configuration["Jwt:Issuer"];
            _jwtAudience = _configuration["Jwt:Audience"];
            _jwtKey = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]);
        }

        public async Task<string> CreateJwtTokenAsync(IEnumerable<Tuple<string, string>> customClaims, Duration expirationTime)
        {
            // Create claims
            // Claims are pieces of information about the user. In this case, two claims are created: Name and PrimarySid (Primary Security Identifier) with values from result.UserDTO.
            var claims = new List<Claim>();

            foreach(var claim in customClaims) {
                claims.Add(new Claim(claim.Item1, claim.Item2));
            }

            // Token descriptor
            // This object describes the token, including the claims, expiration time (set to 4320 minutes, or 3 days), issuer, audience, and the signing credentials (using the HMAC SHA-512 algorithm).
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims), // id, name
                Expires = DateTime.UtcNow.AddTicks(expirationTime.BclCompatibleTicks), // Adjust the expiration time as needed (30 days)
                Issuer = _jwtIssuer,
                Audience = _jwtAudience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(_jwtKey), SecurityAlgorithms.HmacSha512Signature)
            };

            // Generate JWT
            // JwtSecurityTokenHandler is used to create and write the JWT. The token is created based on the tokenDescriptor and then written to a string (jwtToken).
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateJwtSecurityToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);

            // Return JWT
            // If the authentication is successful, the method returns an Ok response with the generated JWT.
            return jwtToken;
        }

        public async Task<IDictionary<string, Object>> VerifyJwtTokenAsync(string jwtToken)
        {
            TokenValidationParameters tokenValidationParameters = new TokenValidationParameters
            {
                ValidAudience = _jwtAudience,
                ValidIssuer = _jwtIssuer,
                IssuerSigningKey = new SymmetricSecurityKey(_jwtKey),

                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ClockSkew = new TimeSpan(0), //Otherwise it defaults to 5 mins buffer for expiry/before times
                ValidateIssuerSigningKey = true,
            };
                
            // Retrieve JWT configuration
            // These lines retrieve the JWT configuration values (Issuer, Audience, and Key) from the application's configuration (e.g., appsettings.json).

            var tokenHandler = new JwtSecurityTokenHandler();
            var result = await tokenHandler.ValidateTokenAsync(jwtToken, tokenValidationParameters);

            if (!result.IsValid)
                throw result.Exception;

            return result.Claims;
        }
    }
}
