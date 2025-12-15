using CinemaReservation.Domain.Entities;
using CinemaReservation.DTOs.Ticket;
using CinemaReservation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaReservation.Services;

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;

    public TicketService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReserveTicketResponse?> ReserveAsync(ReserveTicketRequest request, Guid userId)
    {
        var screeningExists = await _context.Screenings.AnyAsync(s => s.Id == request.ScreeningId);
        if (!screeningExists)
        {
            return null;
        }

        var seatTaken = await _context.Tickets
            .AnyAsync(t => t.ScreeningId == request.ScreeningId && t.SeatNumber == request.SeatNumber);
        if (seatTaken)
        {
            return null;
        }

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            ScreeningId = request.ScreeningId,
            SeatNumber = request.SeatNumber,
            UserId = userId,
            ReservedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return new ReserveTicketResponse
        {
            ReservationId = ticket.Id
        };
    }
}
