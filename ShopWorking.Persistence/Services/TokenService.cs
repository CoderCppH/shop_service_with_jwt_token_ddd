using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopWorking.Application.Interface.Auth;
using ShopWorking.DataAccess.Postgres.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;


namespace ShopWorking.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private string _secretKey;
        private string _issuer;
        private string _audience;

        public TokenService(IConfiguration configuration) 
        {
            _configuration = configuration;
            _secretKey = _configuration["Jwt:SecretKey"] ?? string.Empty;
            _issuer = _configuration["Jwt:Issuer"] ?? string.Empty;
            _audience = _configuration["Jwt:Audience"] ?? string.Empty;

            if( string.IsNullOrEmpty(_secretKey) |
                string.IsNullOrEmpty(_issuer) | 
                string.IsNullOrEmpty(_audience)) 
            {
                throw new ArgumentException("Jwt configuration is missing");
            }
        }


        public string GenerateToken(PersonEntity person)
        {

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, person.Login),
                new Claim(ClaimTypes.Email, person.Email),
                new Claim(ClaimTypes.Role, person.Role.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GetPersonInfoFromToken(string token,  string claimType)
        {
            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

            var valueClaim = jwtToken.Claims.FirstOrDefault( c => c.Type == claimType);

            return valueClaim?.Value ?? string.Empty;
        }

        public bool ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var key = Encoding.UTF8.GetBytes(_secretKey);

                var validateTokenParametors = new TokenValidationParameters
                {

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                tokenHandler.ValidateToken(
                    token, 
                    validateTokenParametors, 
                    out SecurityToken security);

                return true;
            }
            catch 
            {
                return false;
            }
        }
    }
}
