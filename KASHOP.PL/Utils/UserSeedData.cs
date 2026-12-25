using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace KASHOP.PL.Utils
{
    public class UserSeedData : IISeedData
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public UserSeedData(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task DataSeed()
        {
            await CreateUserAsync("superadmin@kashop.com", "superadmin","super admin", _configuration["SeedUser:SuperAdminPassword"], "SuperAdmin");
            await CreateUserAsync("admin@kashop.com", "admin", "admin", _configuration["SeedUser:AdminPassword"], "Admin");
            await CreateUserAsync("user@kashop.com", "user", "regular user", _configuration["SeedUser:UserPassword"], "User");
        }


        private async Task CreateUserAsync(string email, string userName, string fullName, string password, string role)
        {
            if (await _userManager.FindByEmailAsync(email) is not null || await _userManager.FindByNameAsync(userName) is not null) return;

            var user = new ApplicationUser
            {
                Email = email,
                UserName = userName,
                FullName = fullName,
                PhoneNumber = "0598777777",
                City="test",
                EmailConfirmed = true
            };


            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded) throw new InvalidOperationException($"Failed to seed user {email} : {GetErrors(createResult)}");

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if(!roleResult.Succeeded) throw new InvalidOperationException($"Failed to seed Role {role} to {email} : {GetErrors(roleResult)} ");

        }

        private static string GetErrors(IdentityResult result) 
        {
            return string.Join(",", result.Errors.Select(e => e.Description));
            
        }
    }
}
