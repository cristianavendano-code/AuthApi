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
            // add logic here
            try
            {
                await _authService.RegisterAsync(request);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    message = "User registered. Check your email to activate the account."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }

        }

        [HttpGet("activate-account")]
        public async Task<IActionResult> ActivateAccount([FromBody] ActivateAccountRequestDto request)
        {
            await _authService.ActivateAccountAsync(request);
            return Ok(new { message = "Account activated successfully." });
        }

        //add login

    }
}
