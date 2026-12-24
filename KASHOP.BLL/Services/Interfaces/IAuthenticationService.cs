using KASHOP.BLL.Common;
using KASHOP.DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<Result<bool>> RegisterAsync(RegisterRequest request);
        Task<Result<AuthTokens>> LoginAsync(LoginRequest request);
        Task<Result<bool>> ConfirnmEmail(ConfirmEmailRequest request);
        Task<Result<string>> RefreshAsync(string refreshToken);
        Task<Result<bool>> LogoutAsync(string refreshToken);
    }
}
