using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.DataProtection;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Classes
{
    public class TokenService : ITokenService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly IDataProtector _protection;

        public TokenService(UserManager<ApplicationUser> userManager, IConfiguration config, IDataProtectionProvider protectionProvider)
        {
            _userManager = userManager;
            _config = config;
            _protection = protectionProvider.CreateProtector("KAShop.Security");
        }
        public async Task<string> GenerateJWT(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role,string.Join(",", roles))
            };
            // Continue with JWT generation logic
            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["ApiSettings:SecretKey"]));

            var creds = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
            issuer: _config["ApiSettings:issuer"],
            audience: _config["ApiSettings:audience"],
            claims: userClaims,
            expires: DateTime.UtcNow.AddDays(20),
            signingCredentials: creds
        );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            var protectedToken = _protection.Protect(tokenString);

            Console.WriteLine("Token generated successfully.");

            return protectedToken;
        }
    }
}
