using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using CinemaReservationSystem.Application.DTOs.Show;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Domain.Entities;

namespace CinemaReservationSystem.Application.Services;

public class CachedShowService : IShowService
{
    private readonly IShowService _showService;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachedShowService> _logger;
    private const string CacheKeyPrefix = "shows_";
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

    public CachedShowService(
        IShowService showService,
        IMemoryCache cache,
        ILogger<CachedShowService> logger)
    {
        _showService = showService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ShowResponse> CreateShowAsync(CreateShowRequest request, int createdByUserId)
    {
        var result = await _showService.CreateShowAsync(request, createdByUserId);
        
        // Invalidate cache when new show is created
        _cache.Remove($"{CacheKeyPrefix}all");
        _logger.LogInformation("Cache invalidated for all shows after creating new show");
        
        return result;
    }

    public async Task<IEnumerable<ShowResponse>> GetAllShowsAsync()
    {
        var cacheKey = $"{CacheKeyPrefix}all";
        
        if (_cache.TryGetValue(cacheKey, out IEnumerable<ShowResponse>? cachedShows))
        {
            _logger.LogInformation("Returning cached shows");
            return cachedShows!;
        }

        var shows = await _showService.GetAllShowsAsync();
        var showsList = shows.ToList();

        _cache.Set(cacheKey, showsList, _cacheExpiration);
        _logger.LogInformation("Shows cached for {Minutes} minutes", _cacheExpiration.TotalMinutes);

        return showsList;
    }

    public async Task<ShowResponse?> GetShowByIdAsync(int showId)
    {
        var cacheKey = $"{CacheKeyPrefix}{showId}";
        
        if (_cache.TryGetValue(cacheKey, out ShowResponse? cachedShow))
        {
            _logger.LogInformation("Returning cached show {ShowId}", showId);
            return cachedShow;
        }

        var show = await _showService.GetShowByIdAsync(showId);
        
        if (show != null)
        {
            _cache.Set(cacheKey, show, _cacheExpiration);
            _logger.LogInformation("Show {ShowId} cached for {Minutes} minutes", showId, _cacheExpiration.TotalMinutes);
        }

        return show;
    }

    public Task<Movie?> GetMovieByTitleAsync(string title)
    {
        return _showService.GetMovieByTitleAsync(title);
    }

    public Task<Movie> CreateMovieAsync(string title)
    {
        return _showService.CreateMovieAsync(title);
    }

    public Task<Hall?> GetHallByNameAsync(string name)
    {
        return _showService.GetHallByNameAsync(name);
    }

    public Task<Hall> CreateHallAsync(string name)
    {
        return _showService.CreateHallAsync(name);
    }
}

