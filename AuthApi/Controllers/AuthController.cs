using AuthApi.DTO;
using AuthApi.Interfaces;
using AuthApi.Models;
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

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginRequestDto request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
