using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Enums;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.Infrastructure.Repositories;

public class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    public ReservationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(r => r.Show)
            .ThenInclude(s => s.Movie)
            .Include(r => r.Show)
            .ThenInclude(s => s.Hall)
            .Include(r => r.Seat)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetReservationsByShowIdAsync(int showId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Include(r => r.Seat)
            .Where(r => r.ShowId == showId)
            .ToListAsync();
    }

    public async Task<bool> IsSeatReservedAsync(int showId, int seatId)
    {
        return await _dbSet
            .AnyAsync(r => r.ShowId == showId && r.SeatId == seatId && r.Status == ReservationStatus.Confirmed);
    }
}

