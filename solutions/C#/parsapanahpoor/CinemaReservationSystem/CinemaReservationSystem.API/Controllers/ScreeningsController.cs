using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CinemaReservationSystem.Application.DTOs.Show;
using CinemaReservationSystem.Application.Interfaces;

namespace CinemaReservationSystem.API.Controllers;

/// <summary>
/// Controller for screening operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ScreeningsController : ControllerBase
{
    private readonly IShowService _showService;
    private readonly ILogger<ScreeningsController> _logger;

    public ScreeningsController(IShowService showService, ILogger<ScreeningsController> logger)
    {
        _showService = showService;
        _logger = logger;
    }

    /// <summary>
    /// Get all available screenings (public endpoint)
    /// </summary>
    /// <returns>List of all screenings</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ShowResponse>>> GetAllScreenings()
    {
        var screenings = await _showService.GetAllShowsAsync();
        return Ok(screenings);
    }

    /// <summary>
    /// Get a specific screening by ID (public endpoint)
    /// </summary>
    /// <param name="id">Screening ID</param>
    /// <returns>Screening details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ShowResponse>> GetScreeningById(int id)
    {
        var screening = await _showService.GetShowByIdAsync(id);
        if (screening == null)
        {
            return NotFound(new { message = "Screening not found" });
        }
        return Ok(screening);
    }

    /// <summary>
    /// Create a new screening (Admin only with screenings:write scope)
    /// </summary>
    /// <param name="request">Screening creation details</param>
    /// <returns>Created screening</returns>
    [HttpPost]
    [Authorize(Policy = "AdminWithScreeningsWrite")]
    public async Task<ActionResult<ShowResponse>> CreateScreening([FromBody] CreateScreeningRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Get user ID from sub claim
        var userIdClaim = User.FindFirst("sub")?.Value 
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        _logger.LogInformation("Admin user {UserId} is creating a new screening for {MovieTitle}", userId, request.MovieTitle);

        // Find or create movie by title
        var movie = await _showService.GetMovieByTitleAsync(request.MovieTitle);
        if (movie == null)
        {
            movie = await _showService.CreateMovieAsync(request.MovieTitle);
        }

        // Find or create hall by name
        var hall = await _showService.GetHallByNameAsync(request.Hall);
        if (hall == null)
        {
            hall = await _showService.CreateHallAsync(request.Hall);
        }

        var screening = await _showService.CreateShowAsync(new CreateShowRequest
        {
            MovieId = movie.Id,
            HallId = hall.Id,
            ShowTime = request.StartsAt,
            Price = 10.00m // Default price
        }, userId);

        return CreatedAtAction(nameof(GetScreeningById), new { id = screening.Id }, screening);
    }
}

/// <summary>
/// Request model for creating a new screening (matching documentation format)
/// </summary>
public class CreateScreeningRequest
{
    /// <summary>
    /// Movie title
    /// </summary>
    public string MovieTitle { get; set; } = string.Empty;
    
    /// <summary>
    /// Screening start time
    /// </summary>
    public DateTime StartsAt { get; set; }
    
    /// <summary>
    /// Hall name (e.g., "Hall 1")
    /// </summary>
    public string Hall { get; set; } = string.Empty;
}
