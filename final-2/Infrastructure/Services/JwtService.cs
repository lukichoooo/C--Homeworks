using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Core.Dtos;
using Core.Entities;
using Core.Interfaces;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace Infrastructure.Services
{
    public class JwtService(IOptions<JwtSettings> options) : IJwtService
    {
        private readonly JwtSettings _settings = options.Value;

        public string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim("role", user.Role.ToString()),
                new Claim("email", user.Email),
                new Claim("Id", user.Id.ToString())
            };
            var token = new JwtSecurityToken(
                    issuer: _settings.Issuer,
                    audience: _settings.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(_settings.DurationInMinutes),
                    signingCredentials: creds
                    );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
