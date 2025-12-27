using CinemaApi.Data;
using CinemaApi.DTOs;
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;
        private readonly IScreeningService _screeningService;

        public TicketService(ApplicationDbContext context, IScreeningService screeningService)
        {
            _context = context;
            _screeningService = screeningService;
        }

        public async Task<ReserveTicketResponseDto> ReserveTicketAsync(ReserveTicketRequestDto request, Guid userId)
        {
            var screening = await _screeningService.GetScreeningByIdAsync(request.ScreeningId);

            if (screening == null)
            {
                throw new KeyNotFoundException($"Screening with ID {request.ScreeningId} not found");
            }

            if (screening.StartsAt <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Cannot reserve tickets for past screenings");
            }

            if (!await _screeningService.HasAvailableSeatsAsync(request.ScreeningId))
            {
                throw new InvalidOperationException("No available seats for this screening");
            }

            // Check if seat is already taken
            var existingTicket = await _context.Tickets
                .AnyAsync(t => t.ScreeningId == request.ScreeningId
                    && t.SeatNumber == request.SeatNumber
                    && t.Status == "Reserved");

            if (existingTicket)
            {
                throw new InvalidOperationException($"Seat {request.SeatNumber} is already reserved");
            }

            var ticket = new Ticket
            {
                ScreeningId = request.ScreeningId,
                UserId = userId,
                SeatNumber = request.SeatNumber,
                ReservedAt = DateTime.UtcNow,
                Status = "Reserved"
            };

            // Update available seats
            screening.AvailableSeats--;

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return new ReserveTicketResponseDto
            {
                ReservationId = ticket.Id,
                Status = ticket.Status,
                ReservationCode = ticket.ReservationCode,
                ReservedAt = ticket.ReservedAt,
                ExpiresAt = ticket.ExpiresAt!.Value,
                SeatNumber = ticket.SeatNumber,
                MovieTitle = screening.MovieTitle,
                ScreeningTime = screening.StartsAt
            };
        }

        public async Task<bool> CancelReservationAsync(Guid reservationId, Guid userId)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Screening)
                .FirstOrDefaultAsync(t => t.Id == reservationId && t.UserId == userId);

            if (ticket == null || ticket.Status != "Reserved")
            {
                return false;
            }

            // Return seat to available seats
            if (ticket.Screening != null)
            {
                ticket.Screening.AvailableSeats++;
            }

            ticket.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ReserveTicketResponseDto>> GetUserReservationsAsync(Guid userId)
        {
            var tickets = await _context.Tickets
                .Include(t => t.Screening)
                .Where(t => t.UserId == userId && t.Status == "Reserved")
                .OrderByDescending(t => t.ReservedAt)
                .ToListAsync();

            return tickets.Select(t => new ReserveTicketResponseDto
            {
                ReservationId = t.Id,
                Status = t.Status,
                ReservationCode = t.ReservationCode,
                ReservedAt = t.ReservedAt,
                ExpiresAt = t.ExpiresAt!.Value,
                SeatNumber = t.SeatNumber,
                MovieTitle = t.Screening?.MovieTitle ?? "Unknown",
                ScreeningTime = t.Screening?.StartsAt ?? DateTime.MinValue
            });
        }
    }
}