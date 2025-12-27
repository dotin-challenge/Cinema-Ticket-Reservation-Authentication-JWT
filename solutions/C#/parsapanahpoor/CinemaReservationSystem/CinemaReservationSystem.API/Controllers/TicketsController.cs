using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CinemaReservationSystem.Application.DTOs.Reservation;
using CinemaReservationSystem.Application.Interfaces;

namespace CinemaReservationSystem.API.Controllers;

/// <summary>
/// Controller for ticket reservation operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IReservationService _reservationService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(
        IReservationService reservationService,
        ILogger<TicketsController> logger)
    {
        _reservationService = reservationService;
        _logger = logger;
    }

    /// <summary>
    /// Reserve a ticket for a screening (authenticated users with tickets:reserve scope)
    /// </summary>
    /// <param name="request">Ticket reservation details</param>
    /// <returns>Reservation confirmation</returns>
    [HttpPost("reserve")]
    [Authorize(Policy = "RequireTicketsReserve")]
    public async Task<ActionResult<TicketReservationResponse>> ReserveTicket([FromBody] ReserveTicketRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Get user ID from sub claim (try both "sub" and ClaimTypes.NameIdentifier)
        var userIdClaim = User.FindFirst("sub")?.Value 
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        _logger.LogInformation("User {UserId} is reserving ticket for screening {ScreeningId}, seat {SeatNumber}", 
            userId, request.ScreeningId, request.SeatNumber);

        // Find seat by seat number
        var reservation = await _reservationService.CreateReservationByScreeningAndSeatAsync(
            request.ScreeningId, 
            request.SeatNumber, 
            userId);

        return Ok(new TicketReservationResponse
        {
            ReservationId = reservation.Id.ToString(),
            Status = "Reserved"
        });
    }

    /// <summary>
    /// Get all reservations for the current user
    /// </summary>
    /// <returns>List of user's reservations</returns>
    [HttpGet("my-reservations")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ReservationResponse>>> GetMyReservations()
    {
        // Get user ID from sub claim (try both "sub" and ClaimTypes.NameIdentifier)
        var userIdClaim = User.FindFirst("sub")?.Value 
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        var reservations = await _reservationService.GetUserReservationsAsync(userId);
        return Ok(reservations);
    }
}

/// <summary>
/// Request model for ticket reservation (matching documentation format)
/// </summary>
public class ReserveTicketRequest
{
    /// <summary>
    /// Screening ID
    /// </summary>
    public int ScreeningId { get; set; }
    
    /// <summary>
    /// Seat number (e.g., "E12")
    /// </summary>
    public string SeatNumber { get; set; } = string.Empty;
}

/// <summary>
/// Response model for ticket reservation (matching documentation format)
/// </summary>
public class TicketReservationResponse
{
    /// <summary>
    /// Unique reservation ID
    /// </summary>
    public string ReservationId { get; set; } = string.Empty;
    
    /// <summary>
    /// Reservation status
    /// </summary>
    public string Status { get; set; } = string.Empty;
}
