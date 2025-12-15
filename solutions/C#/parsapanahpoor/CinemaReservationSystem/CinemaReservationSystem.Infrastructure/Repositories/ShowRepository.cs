using Microsoft.EntityFrameworkCore;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;
using CinemaReservationSystem.Infrastructure.Data;

namespace CinemaReservationSystem.Infrastructure.Repositories;

public class ShowRepository : Repository<Show>, IShowRepository
{
    public ShowRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Show>> GetShowsByMovieIdAsync(int movieId)
    {
        return await _dbSet
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Where(s => s.MovieId == movieId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Show>> GetShowsByHallIdAsync(int hallId)
    {
        return await _dbSet
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .Where(s => s.HallId == hallId)
            .ToListAsync();
    }

    public async Task<Show?> GetShowWithDetailsAsync(int showId)
    {
        return await _dbSet
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .FirstOrDefaultAsync(s => s.Id == showId);
    }

    public async Task<IEnumerable<Show>> GetAllShowsWithDetailsAsync()
    {
        return await _dbSet
            .Include(s => s.Movie)
            .Include(s => s.Hall)
            .ToListAsync();
    }
}

