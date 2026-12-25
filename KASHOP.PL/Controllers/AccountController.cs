using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthenticationService _AuthenticationService;
        private const string RefreshTokenCookies = "RefreshToken";

        public AccountController(IAuthenticationService authenticationService)
        {
            _AuthenticationService = authenticationService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _AuthenticationService.RegisterAsync(request);
            return Ok(result);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _AuthenticationService.LoginAsync(request);
            if (!result.Success) return NotFound();

            var tokens= result.Data;
            SetRefreshTokenCookies(tokens.RefreshToken, tokens.RefreshTokenExpiresAt);

            return Ok(new LoginResponse { AccessToken = tokens.AccessToken });
        }
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
        {
            var result = await _AuthenticationService.ConfirnmEmail(request);
            if (result == null) return BadRequest();
            return Ok("Email confirmed successfully.");
        }

        
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized( new { errors = new[] { "refresh token is missing" } });
            }

            var result = await _AuthenticationService.RefreshAsync(refreshToken);
            if (!result.Success)
            {
                return Unauthorized();
            }

            return Ok(new LoginResponse { AccessToken = result.Data });
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies[RefreshTokenCookies];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _AuthenticationService.LogoutAsync(refreshToken);
            }
            DeleteRefreshTokenCookie();

            return NoContent();
        }
        //helper
        private void DeleteRefreshTokenCookie()
        {
            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/Account"
            };
            Response.Cookies.Delete(RefreshTokenCookies, cookiesOptions);
        }
        private void SetRefreshTokenCookies(string refreshToken, DateTime expiresAt) 
        {
            var cookiesOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiresAt,
                Path = "/api/Account"
            };
            Response.Cookies.Append(RefreshTokenCookies, refreshToken, cookiesOptions);
        }

    }
}
