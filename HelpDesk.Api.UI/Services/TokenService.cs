using HelpDesk.Api.Data.Dto;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HelpDesk.Api.UI.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly string _key;
        private readonly double _expireMinutes;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            var jwt = _configuration.GetSection("Jwt");
            _issuer = jwt["Issuer"] ?? string.Empty;
            _audience = jwt["Audience"] ?? string.Empty;
            _key = jwt["Key"] ?? string.Empty;
            _expireMinutes = double.TryParse(jwt["ExpireMinutes"], out var m) ? m : 60;
        }

        public string GenerateToken(UserDto userDto, UserRolesDto userRolesDto)
        {
            if (userDto == null) throw new ArgumentNullException(nameof(userDto));
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Sid, userDto.Id),
                new Claim(ClaimTypes.Email, userDto.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, $"{userDto.FirstName} {userDto.LastName}")
            };

            if (userRolesDto?.Roles != null)
            {
                foreach (var role in userRolesDto.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_expireMinutes),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        }
    }
}
