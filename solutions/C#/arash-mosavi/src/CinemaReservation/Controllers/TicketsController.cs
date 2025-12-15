using System.Security.Claims;
using CinemaReservation.DTOs.Ticket;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaReservation.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost("reserve")]
    [Authorize(Policy = "RequireTicketsReserve")]
    [ProducesResponseType(typeof(ReserveTicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reserve([FromBody] ReserveTicketRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue("sub")!);
        var result = await _ticketService.ReserveAsync(request, userId);

        if (result is null)
        {
            return BadRequest(new { message = "Reservation failed. Screening not found or seat already taken." });
        }

        return Ok(result);
    }
}
