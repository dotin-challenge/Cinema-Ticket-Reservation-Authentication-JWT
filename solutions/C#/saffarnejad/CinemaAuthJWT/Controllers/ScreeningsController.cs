using CinemaAuthJWT.Data;
using CinemaAuthJWT.DTOs;
using CinemaAuthJWT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaAuthJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreeningsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ScreeningsController> _logger;

        public ScreeningsController(ApplicationDbContext context, ILogger<ScreeningsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetScreenings([FromQuery] DateTime? fromDate = null)
        {
            var query = _context.Screenings.AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(s => s.StartsAt >= fromDate.Value);
            }
            else
            {
                query = query.Where(s => s.StartsAt >= DateTime.UtcNow);
            }

            var screenings = await query
                .OrderBy(s => s.StartsAt)
                .Select(s => new
                {
                    s.Id,
                    s.MovieTitle,
                    s.Hall,
                    s.StartsAt,
                    s.TotalSeats,
                    s.AvailableSeats,
                    s.CreatedAt
                })
                .ToListAsync();

            return Ok(screenings);
        }

        [HttpPost]
        [Authorize(Policy = "AdminPolicy")]
        public async Task<ActionResult> AddScreening([FromBody] AddScreeningRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized();
                }

                if (request.StartsAt <= DateTime.UtcNow.AddHours(1))
                {
                    return BadRequest(new ErrorResponse
                    {
                        Type = "validation_error",
                        Message = "Screening must start at least 1 hour from now"
                    });
                }

                var overlappingScreening = await _context.Screenings
                    .AnyAsync(s => s.Hall == request.Hall &&
                                   s.StartsAt.AddHours(3) > request.StartsAt &&
                                   request.StartsAt.AddHours(3) > s.StartsAt);

                if (overlappingScreening)
                {
                    return Conflict(new ErrorResponse
                    {
                        Type = "validation_error",
                        Message = $"Hall {request.Hall} is already booked for the requested time"
                    });
                }

                var screening = new Screening
                {
                    Id = Guid.NewGuid(),
                    MovieTitle = request.MovieTitle,
                    Hall = request.Hall,
                    StartsAt = request.StartsAt.ToUniversalTime(),
                    TotalSeats = request.TotalSeats,
                    AvailableSeats = request.TotalSeats,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.Screenings.Add(screening);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Screening added successfully. ScreeningId: {ScreeningId}, Movie: {MovieTitle}, AddedBy: {UserId}",
                    screening.Id, screening.MovieTitle, userId);

                return CreatedAtAction(nameof(GetScreenings), new { id = screening.Id }, new
                {
                    screening.Id,
                    screening.MovieTitle,
                    screening.Hall,
                    screening.StartsAt,
                    screening.TotalSeats,
                    screening.AvailableSeats,
                    screening.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding screening for movie: {MovieTitle}", request.MovieTitle);
                return StatusCode(500, new ErrorResponse
                {
                    Type = "server_error",
                    Message = "An error occurred while adding the screening"
                });
            }
        }
    }
}
