using CinemaApi.DTOs;
using CinemaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CinemaApi.Controllers
{
    [Route("api/tickets")]
    [ApiController]
    [Authorize] // All endpoints in this controller require authentication
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveTicket([FromBody] ReserveTicketRequestDto request)
        {
            // 1. Check if token has the required scope
            var scopeClaim = User.FindFirst("scope")?.Value;
            if (string.IsNullOrEmpty(scopeClaim) || !scopeClaim.Contains("tickets:reserve"))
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

            // 3. Reserve the ticket
            try
            {
                var result = await _ticketService.ReserveTicketAsync(request, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}