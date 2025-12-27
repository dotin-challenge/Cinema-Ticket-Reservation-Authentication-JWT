using CinemaTicketAuth.Data;
using CinemaTicketAuth.DTOs;
using CinemaTicketAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CinemaTicketAuth.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IScreeningRepository _screeningRepository;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(
            IReservationRepository reservationRepository,
            IScreeningRepository screeningRepository,
            ILogger<TicketsController> logger)
        {
            _reservationRepository = reservationRepository;
            _screeningRepository = screeningRepository;
            _logger = logger;
        }

        [HttpPost("reserve")]
        [Authorize(Policy = "TicketsReserve")]
        public async Task<IActionResult> Reserve([FromBody] ReserveTicketRequest request)
        {
            var screening = await _screeningRepository.GetByIdAsync(request.ScreeningId);
            if (screening == null)
            {
                return NotFound(new { error = "Screening not found" });
            }

            var isReserved = await _reservationRepository.IsSeatReservedAsync(
                request.ScreeningId,
                request.SeatNumber);

            if (isReserved)
            {
                return BadRequest(new { error = "Seat already reserved" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value ??
                              User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { error = "Invalid user" });
            }

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                ScreeningId = request.ScreeningId,
                SeatNumber = request.SeatNumber,
                UserId = userId,
                Status = "Reserved"
            };

            await _reservationRepository.CreateAsync(reservation);

            _logger.LogInformation(
                "User {UserId} reserved seat {SeatNumber} for screening {ScreeningId}",
                userId,
                request.SeatNumber,
                request.ScreeningId);

            return Ok(new ReserveTicketResponse
            {
                ReservationId = reservation.Id,
                Status = reservation.Status
            });
        }
    }
}
