using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateJWT(ApplicationUser user);
        string GenerateRefreshToken();
        string HashToken(string token);

    }
}
