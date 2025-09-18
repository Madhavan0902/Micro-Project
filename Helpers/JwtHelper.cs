using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
 
namespace CelebrationPortal.API.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _config;
 
        public JwtHelper(IConfiguration config)
        {
            _config = config;
        }
 
        public string GenerateToken(string username, string role, string empId)
        {
            // 🔑 Secret Key from appsettings.json
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
 
            // ✅ Claims → info stored inside token
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),   // username
                new Claim(ClaimTypes.Role, role),       // role
                new Claim("EmpId", empId)               // custom claim for empId
            };
 
            // ✅ Token creation
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2), // valid for 2 hrs
                signingCredentials: creds
            );
 
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
 