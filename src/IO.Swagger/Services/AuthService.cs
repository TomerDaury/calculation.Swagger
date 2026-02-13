using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.Text;
using System;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using IO.Swagger.Models;

namespace IO.Swagger.Services
{

    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public AuthService(IConfiguration config)
        {
            _config = config;
        }
        public TokenResponse GenerateToken()
        {
            // נגדיר את זמן התפוגה במשתנה נפרד
            var expirationTime = DateTime.Now.AddMinutes(15);

            var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: new[] { new Claim(ClaimTypes.Name, "CalculatorUser") },
                //  זמן תפוגה לטוקן
                expires: expirationTime,
                signingCredentials: creds
            );

            return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), expirationTime);
        }
    }
}
