using CinemaAuthJWT.Data;
using CinemaAuthJWT.DTOs;
using CinemaAuthJWT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAuthJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(ApplicationDbContext context, ILogger<TicketsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("reserve")]
        [Authorize(Policy = "UserPolicy")]
        public async Task<ActionResult<ReserveTicketResponse>> ReserveTicket([FromBody] ReserveTicketRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized();
                }

                var screening = await _context.Screenings.FindAsync(request.ScreeningId);
                if (screening == null)
                {
                    return BadRequest(new ErrorResponse
                    {
                        Type = "validation_error",
                        Message = "Screening not found"
                    });
                }

                if (screening.StartsAt <= DateTime.UtcNow)
                {
                    return BadRequest(new ErrorResponse
                    {
                        Type = "validation_error",
                        Message = "Screening has already started"
                    });
                }

                var isSeatTaken = await _context.Reservations
                    .AnyAsync(r => r.ScreeningId == request.ScreeningId &&
                                   r.SeatNumber == request.SeatNumber &&
                                   r.Status == ReservationStatus.Reserved);

                if (isSeatTaken)
                {
                    return Conflict(new ErrorResponse
                    {
                        Type = "validation_error",
                        Message = $"Seat {request.SeatNumber} is already reserved"
                    });
                }

                var reservation = new Reservation
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ScreeningId = request.ScreeningId,
                    SeatNumber = request.SeatNumber,
                    ReservedAt = DateTime.UtcNow,
                    Status = ReservationStatus.Reserved
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Ticket reserved successfully. ReservationId: {ReservationId}, UserId: {UserId}", reservation.Id, userId);

                return Ok(new ReserveTicketResponse
                {
                    ReservationId = reservation.Id,
                    Status = reservation.Status.ToString(),
                    ReservedAt = reservation.ReservedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reserving ticket for ScreeningId: {ScreeningId}", request.ScreeningId);
                return StatusCode(500, new ErrorResponse
                {
                    Type = "server_error",
                    Message = "An error occurred while reserving the ticket"
                });
            }
        }

        [HttpGet("my-reservations")]
        [Authorize]
        public async Task<ActionResult> GetMyReservations()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var reservations = await _context.Reservations
                .Where(r => r.UserId == userId)
                .Include(r => r.Screening)
                .OrderByDescending(r => r.ReservedAt)
                .Select(r => new
                {
                    r.Id,
                    r.Screening.MovieTitle,
                    r.Screening.Hall,
                    r.Screening.StartsAt,
                    r.SeatNumber,
                    r.Status,
                    r.ReservedAt
                })
                .ToListAsync();

            return Ok(reservations);
        }
    }
}
