using CinemaApi.DTOs;
using CinemaApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Net;

namespace CinemaApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [EnableRateLimiting("LoginRateLimit")] // Apply rate limiting to all endpoints in this controller
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IRateLimitingService _rateLimitingService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService,
            IRateLimitingService rateLimitingService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _rateLimitingService = rateLimitingService;
            _logger = logger;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var ipAddress = GetClientIpAddress();

            try
            {
                _logger.LogInformation("Login attempt for Username: {Username} from IP: {IpAddress}",
                    request.Username, ipAddress);

                // Check rate limiting
                var rateLimitInfo = await _rateLimitingService.GetLoginRateLimitInfoAsync(request.Username, ipAddress);

                if (!rateLimitInfo.IsAllowed)
                {
                    _logger.LogWarning("Login blocked for {Username} - {Message}",
                        request.Username, rateLimitInfo.Message);

                    return StatusCode(StatusCodes.Status429TooManyRequests, new
                    {
                        message = rateLimitInfo.Message,
                        retryAfter = rateLimitInfo.LockoutEnd?.ToString("o")
                    });
                }

                // Attempt login
                var response = await _authService.LoginAsync(request);

                // Record successful login
                await _rateLimitingService.RecordSuccessfulLoginAsync(request.Username, ipAddress);

                _logger.LogInformation("User {Username} logged in successfully from {IpAddress}",
                    request.Username, ipAddress);

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                // Record failed attempt
                await _rateLimitingService.RecordFailedLoginAttemptAsync(request.Username, ipAddress);

                // Get updated rate limit info
                var updatedInfo = await _rateLimitingService.GetLoginRateLimitInfoAsync(request.Username, ipAddress);

                _logger.LogWarning("Failed login attempt for username: {Username} from {IpAddress}. Attempts remaining: {Attempts}",
                    request.Username, ipAddress, updatedInfo.AttemptsRemaining);

                // Return 401 with rate limit info
                return Unauthorized(new
                {
                    message = "Invalid credentials",
                    attemptsRemaining = updatedInfo.AttemptsRemaining,
                    isLocked = !updatedInfo.IsAllowed,
                    lockoutEnd = updatedInfo.LockoutEnd
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", request.Username);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred during login" });
            }
        }

        private string GetClientIpAddress()
        {
            // Try to get IP from headers (for proxies/load balancers)
            var forwardedFor = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',').FirstOrDefault()?.Trim();
            }

            // Fall back to connection remote IP
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}