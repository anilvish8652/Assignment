using Microsoft.AspNetCore.Mvc;
using Petr.Services;
using Microsoft.Extensions.Localization;
using Petr.Interface;

namespace Petr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<AuthController> _localizer;
        private readonly IResponseHelper _responseHelper;

        public AuthController(IAuthService authService, IResponseHelper responseHelper, IStringLocalizer<AuthController> localizer)
        {
            _authService = authService;
            _localizer = localizer;
            _responseHelper = responseHelper;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            try
            {
                var (access, refresh) = await _authService.AuthenticateAsync(req.Username, req.Password);
                return Ok(new { accessToken = access, refreshToken = refresh, message = _localizer["LoginSuccess"] });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = _localizer["InvalidCredentials"] });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
        {
            try
            {
                var (access, refresh) = await _authService.RefreshTokenAsync(req.RefreshToken);
                return Ok(new { accessToken = access, refreshToken = refresh, message = _localizer["TokenRefreshed"] });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = _localizer["InvalidRefreshToken"] });
            }
        }
    }

    public class LoginRequest { public string Username { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; }
    public class RefreshRequest { public string RefreshToken { get; set; } = string.Empty; }
}
