using KASHOP.BLL.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Policy = AppRoles.Admin)]
    public class UsersController : ControllerBase
    {
        public UsersController()
                {
                    
                }

        [Authorize(Policy = AppRoles.SuperAdmin)]
        public async Task<IActionResult> ChangeRole()
        {
            return Ok();
        }
    }
}
