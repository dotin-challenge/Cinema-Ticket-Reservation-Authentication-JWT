using CinemaApi.DTOs;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CinemaApi.Controllers
{
    [Route("api/screenings")]
    [ApiController]
    [Authorize]
    public class ScreeningsController : ControllerBase
    {
        private readonly IScreeningService _screeningService;

        public ScreeningsController(IScreeningService screeningService)
        {
            _screeningService = screeningService;
        }

        [HttpPost("screenings")]        
        public async Task<IActionResult> CreateScreening([FromBody] CreateScreeningRequestDto request)
        {
            // 1. Check if token has the required scope
            var scopeClaim = User.FindFirst("scope")?.Value;
            if (string.IsNullOrEmpty(scopeClaim) || !scopeClaim.Contains("screenings:write"))
            {
                return Forbid(); // 403 - Valid token but missing required scope
            }

            // 2. Get user ID from token
            //var userIdClaim = User.FindFirst("sub")?.Value;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                               ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(); // 401 - Invalid token
            }

            try
            {
                var createdBy = User.FindFirst("email")?.Value ?? "unknown";
                var screening = await _screeningService.CreateScreeningAsync(request, createdBy);
                return Ok(screening);

                //return CreatedAtAction(
                //    nameof(GetActiveScreenings),
                //    new { id = screening.Id },
                //    screening);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}