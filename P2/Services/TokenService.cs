namespace P2.Services
{
    using global::P2.Models;
    using global::P2.Services.Interfaces.P2.Utilities.Jwt;
    using global::P2.Utilities.Jwt;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Text;

    namespace P2.Utilities.Jwt
    {
        public class TokenService : ITokenService
        {
            private readonly JwtSettings  _settings;

            public TokenService(IOptions<JwtSettings> options)
            {
                _settings = options.Value;
            }

            public (string Token, DateTime ExpiresAt) GenerateToken(Usuario usuario)
            {
                var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Email, usuario.Email ?? string.Empty),
                new(ClaimTypes.Name, usuario.fullname)
            };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiresMinutes);

                var token = new JwtSecurityToken(
                    issuer: _settings.Issuer,
                    audience: _settings.Audience,
                    claims: claims,
                    expires: expiresAt,
                    signingCredentials: creds);

                return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
            }
        }
    }
}
