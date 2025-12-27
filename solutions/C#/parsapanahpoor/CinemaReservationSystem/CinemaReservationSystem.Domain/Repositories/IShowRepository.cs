using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Domain.Repositories;

public interface IShowRepository : IRepository<Show>
{
    Task<IEnumerable<Show>> GetShowsByMovieIdAsync(int movieId);
    Task<IEnumerable<Show>> GetShowsByHallIdAsync(int hallId);
    Task<Show?> GetShowWithDetailsAsync(int showId);
    Task<IEnumerable<Show>> GetAllShowsWithDetailsAsync();
}

