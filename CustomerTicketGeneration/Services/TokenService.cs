// Services/TokenService.cs
using CustomerTicketGeneration.Helpers;
using CustomerTicketGeneration.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CustomerTicketGeneration.Helpers;
using CustomerTicketGeneration.Models;

namespace CustomerTicketGeneration.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;

        // Use IOptions<JwtSettings> to get bound settings (recommended)
        public TokenService(IOptions<JwtSettings> options)
        {
            _settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        public string CreateToken(CustomerTicketGeneration.Models.ApplicationUser user, IList<string> roles, out DateTime expiration)
        {
            // defensive checks
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (roles == null) roles = new List<string>();

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim("name", user.Name ?? string.Empty)
            };

            foreach (var role in roles)
            {
                if (!string.IsNullOrWhiteSpace(role))
                    claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key ?? string.Empty));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            expiration = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiration,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        
    }
}
