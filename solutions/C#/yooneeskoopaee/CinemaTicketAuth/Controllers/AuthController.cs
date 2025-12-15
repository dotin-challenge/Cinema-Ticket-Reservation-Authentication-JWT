using CinemaTicketAuth.DTOs;
using CinemaTicketAuth.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketAuth.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Invalid credentials" });
            }

            var response = await _authService.LoginAsync(request);

            if (response == null)
            {                
                return Unauthorized(new { error = "Invalid credentials" });
            }

            _logger.LogInformation("User logged in successfully");
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Invalid input" });
            }

            var success = await _authService.RegisterAsync(request);

            if (!success)
            {
                return BadRequest(new { error = "Registration failed" });
            }

            return Ok(new { message = "User registered successfully" });
        }
    }
}
