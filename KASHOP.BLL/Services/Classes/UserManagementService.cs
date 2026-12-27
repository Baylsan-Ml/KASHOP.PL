using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.DTO;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Classes
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<List<UserResponse>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync(cancellationToken);
            var response = new List<UserResponse>();
            
            foreach(var user in users)
            {
                var role = await _userManager.GetRolesAsync(user);
                var userResponse = user.Adapt<UserResponse>();

                userResponse.Role = role.FirstOrDefault();
                userResponse.IsBlocked = IsBlocked(user);
                response.Add(userResponse);
            }

            return response;
        }

        private static bool IsBlocked(ApplicationUser user)
        {
            return user.LockoutEnd.HasValue
                && user.LockoutEnd > DateTimeOffset.UtcNow.AddYears(100);
        }
    }
}
