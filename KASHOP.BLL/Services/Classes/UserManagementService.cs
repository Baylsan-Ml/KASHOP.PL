using KASHOP.BLL.Common;
using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.DTO;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserManagementService> _logger;

        public UserManagementService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork,
            ILogger<UserManagementService> logger)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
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
            return user.BlockUntil.HasValue
                && user.BlockUntil > DateTimeOffset.UtcNow;
        }

        public async Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request, string currentUserId)
        {
            if (userId == currentUserId) 
                return Result<bool>.Fail("You cannot block yourself..");

            var user = await _userManager.FindByIdAsync(userId);
            if(user is null) 
                return Result<bool>.Fail("User not found");

            var targetRoles= await _userManager.GetRolesAsync(user);
            if(targetRoles.Contains(AppRoles.SuperAdmin)) 
                return Result<bool>.Fail("Superadmin cannot be blocked..");
            if (targetRoles.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(currentUserId);
                var isSuperAdmin = currentUserId != null && 
                    await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);

                if(!isSuperAdmin)
                    return Result<bool>.Fail("Only superadmins can block other admins..");
            }
            var blockUntil = request.DurationInDays is null ? DateTimeOffset.MaxValue 
                : DateTimeOffset.UtcNow.AddDays(request.DurationInDays.Value);

            user.BlockUntil = blockUntil;
            user.BlockReason = request.Reason;
            user.LockoutEnd = blockUntil;

            await _userManager.UpdateAsync(user);
            await RevokRefreshTokenAsync(userId);
            _logger.LogWarning("User {UserId} has been blocked by {CurrentUserId} until {BlockUntil}. Reason: {Reason}",
                userId, currentUserId, blockUntil, request.Reason);

            return Result<bool>.Ok(true, "User blocked successfully.");
        }

        private async Task RevokRefreshTokenAsync(string userId)
        {
            var ActiveTokens = await _unitOfWork.RefreshTokenRepository.GetAllAsync(
               filter: t => t.UserId == userId && t.IsActive 
                );
            foreach (var token in ActiveTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }
            await _unitOfWork.CompleteAsync();
        }

        public async Task<Result<bool>> UnBlockUserAsync(string userId, string currentUserId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<bool>.Fail("User not found");

            var targetRoles = await _userManager.GetRolesAsync(user);

            if (targetRoles.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(currentUserId);
                var isSuperAdmin = currentUserId != null &&
                    await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);

                if (!isSuperAdmin)
                    return Result<bool>.Fail("Only superadmins can unblock other admins..");
            }
            user.BlockUntil = null;
            user.BlockReason = null;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;

            await _userManager.UpdateAsync(user);

            return Result<bool>.Ok(true, "User unblocked successfully.");
        }
    }
}
