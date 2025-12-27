using CinemaReservationSystem.Application.DTOs.Show;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Application.Interfaces;

public interface IShowService
{
    Task<ShowResponse> CreateShowAsync(CreateShowRequest request, int createdByUserId);
    Task<IEnumerable<ShowResponse>> GetAllShowsAsync();
    Task<ShowResponse?> GetShowByIdAsync(int showId);
    Task<Movie?> GetMovieByTitleAsync(string title);
    Task<Movie> CreateMovieAsync(string title);
    Task<Hall?> GetHallByNameAsync(string name);
    Task<Hall> CreateHallAsync(string name);
}

