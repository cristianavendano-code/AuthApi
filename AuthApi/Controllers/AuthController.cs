using AuthApi.DTO;
using AuthApi.Interfaces;
using AuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            await _authService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "User registered. Check your email to activate the account."
            });
        }

        [HttpGet("activate-account")]
        //aqui va dto para token
        public async Task<IActionResult> ActivateAccount([FromBody] string token)
        {
            await _authService.ActivateAccountAsync(token);
            return Ok(new { message = "Account activated successfully." });
        }

        //integrar login

    }
}
