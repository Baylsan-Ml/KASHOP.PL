using KASHOP.DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserResponse>> GetUsersAsync(CancellationToken cancellationToken = default);
        Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request, string currentUserId);
        Task<Result<bool>> UnBlockUserAsync(string userId,  string currentUserId);
    }
}
