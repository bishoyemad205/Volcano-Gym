using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PowerFitess.BLL.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class TokenServices : ITokenServices
    {
        private readonly IOptions<JWTSetting> JWTSetting;

        public TokenServices(IOptions<JWTSetting> JWTSetting)
        {
            this.JWTSetting = JWTSetting;
        }
        public string CreateToken(string userid, string Email, string username, IReadOnlyList<string> roles)
        {
            var claim = new List<Claim>()
            {
               new Claim(ClaimTypes.NameIdentifier, userid),
               new Claim(ClaimTypes.Email , Email) ,
               new Claim(ClaimTypes.Name , username)
            };

            if (roles is not null)
            {
                claim.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            }

            var SecKey = JWTSetting.Value.SecretKey;
            if (string.IsNullOrWhiteSpace(SecKey))
                throw new InvalidOperationException("JWT SecretKey Is Missing");

            if (SecKey.Length < 32)
                throw new InvalidOperationException("JWt Secret Key is Too Short");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecKey));
            var Credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                 issuer: JWTSetting.Value.Issuer,
                 audience: JWTSetting.Value.Audience,
                 expires: DateTime.UtcNow.AddMinutes(JWTSetting.Value.ExpirationMinutes),
                  claims: claim,
                  signingCredentials: Credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JWTSetting
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }
    }
}
