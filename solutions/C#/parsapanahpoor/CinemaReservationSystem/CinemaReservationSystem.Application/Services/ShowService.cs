using CinemaReservationSystem.Application.DTOs.Show;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Common;
using CinemaReservationSystem.Domain.Entities;
using CinemaReservationSystem.Domain.Repositories;

namespace CinemaReservationSystem.Application.Services;

public class ShowService : IShowService
{
    private readonly IShowRepository _showRepository;
    private readonly IRepository<Movie> _movieRepository;
    private readonly IRepository<Hall> _hallRepository;

    public ShowService(
        IShowRepository showRepository,
        IRepository<Movie> movieRepository,
        IRepository<Hall> hallRepository)
    {
        _showRepository = showRepository;
        _movieRepository = movieRepository;
        _hallRepository = hallRepository;
    }

    public async Task<ShowResponse> CreateShowAsync(CreateShowRequest request, int createdByUserId)
    {
        // Validate movie exists
        var movie = await _movieRepository.GetByIdAsync(request.MovieId);
        if (movie == null)
        {
            throw new InvalidOperationException("Movie not found");
        }

        // Validate hall exists
        var hall = await _hallRepository.GetByIdAsync(request.HallId);
        if (hall == null)
        {
            throw new InvalidOperationException("Hall not found");
        }

        // Validate show time is in the future
        if (request.ShowTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Show time must be in the future");
        }

        // Check if there's a conflicting show in the same hall at the same time
        var conflictingShows = await _showRepository.GetShowsByHallIdAsync(request.HallId);
        var movieDuration = TimeSpan.FromMinutes(movie.Duration);
        var showEndTime = request.ShowTime.Add(movieDuration);

        foreach (var existingShow in conflictingShows)
        {
            var existingMovieDuration = TimeSpan.FromMinutes(existingShow.Movie.Duration);
            var existingShowEndTime = existingShow.ShowTime.Add(existingMovieDuration);
            
            // Check for time overlap
            if (request.ShowTime < existingShowEndTime && showEndTime > existingShow.ShowTime)
            {
                throw new InvalidOperationException("There is a conflicting show in this hall at the same time");
            }
        }

        // Create show
        var show = new Show
        {
            MovieId = request.MovieId,
            HallId = request.HallId,
            ShowTime = request.ShowTime,
            Price = request.Price,
            CreatedBy = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };

        await _showRepository.AddAsync(show);

        // Get show with details for response
        var createdShow = await _showRepository.GetShowWithDetailsAsync(show.Id);
        if (createdShow == null)
        {
            throw new InvalidOperationException("Failed to retrieve created show");
        }

        return new ShowResponse
        {
            Id = createdShow.Id,
            MovieId = createdShow.MovieId,
            MovieTitle = createdShow.Movie.Title,
            HallId = createdShow.HallId,
            HallName = createdShow.Hall.Name,
            ShowTime = createdShow.ShowTime,
            Price = createdShow.Price,
            CreatedAt = createdShow.CreatedAt
        };
    }

    public async Task<IEnumerable<ShowResponse>> GetAllShowsAsync()
    {
        var shows = await _showRepository.GetAllShowsWithDetailsAsync();

        return shows.Select(show => new ShowResponse
        {
            Id = show.Id,
            MovieId = show.MovieId,
            MovieTitle = show.Movie.Title,
            HallId = show.HallId,
            HallName = show.Hall.Name,
            ShowTime = show.ShowTime,
            Price = show.Price,
            CreatedAt = show.CreatedAt
        });
    }

    public async Task<ShowResponse?> GetShowByIdAsync(int showId)
    {
        var show = await _showRepository.GetShowWithDetailsAsync(showId);
        
        if (show == null)
        {
            return null;
        }

        return new ShowResponse
        {
            Id = show.Id,
            MovieId = show.MovieId,
            MovieTitle = show.Movie.Title,
            HallId = show.HallId,
            HallName = show.Hall.Name,
            ShowTime = show.ShowTime,
            Price = show.Price,
            CreatedAt = show.CreatedAt
        };
    }

    public async Task<Movie?> GetMovieByTitleAsync(string title)
    {
        var movies = await _movieRepository.GetAllAsync();
        return movies.FirstOrDefault(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Movie> CreateMovieAsync(string title)
    {
        var movie = new Movie
        {
            Title = title,
            Duration = 120,
            Genre = "General",
            Description = "Auto-created movie",
            ReleaseDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _movieRepository.AddAsync(movie);
        return movie;
    }

    public async Task<Hall?> GetHallByNameAsync(string name)
    {
        var halls = await _hallRepository.GetAllAsync();
        return halls.FirstOrDefault(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Hall> CreateHallAsync(string name)
    {
        var hall = new Hall
        {
            Name = name,
            Capacity = 100,
            CreatedAt = DateTime.UtcNow
        };

        await _hallRepository.AddAsync(hall);
        return hall;
    }
}

