using CinemaTicketAuth.Data;
using CinemaTicketAuth.DTOs;
using CinemaTicketAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketAuth.Controllers
{
    [ApiController]
    [Route("api/screenings")]
    public class ScreeningsController : ControllerBase
    {
        private readonly IScreeningRepository _screeningRepository;
        private readonly ILogger<ScreeningsController> _logger;

        public ScreeningsController(
            IScreeningRepository screeningRepository,
            ILogger<ScreeningsController> logger)
        {
            _screeningRepository = screeningRepository;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var screenings = await _screeningRepository.GetAllAsync();
            return Ok(screenings);
        }

        [HttpPost]
        [Authorize(Policy = "AdminWithScreeningsWrite")]
        public async Task<IActionResult> Create([FromBody] CreateScreeningRequest request)
        {
            var screening = new Screening
            {
                MovieTitle = request.MovieTitle,
                StartsAt = request.StartsAt,
                Hall = request.Hall
            };

            var created = await _screeningRepository.CreateAsync(screening);

            var userId = User.FindFirst("userId")?.Value;
            _logger.LogInformation(
                "Admin {UserId} created screening {ScreeningId}",
                userId,
                created.Id);

            return CreatedAtAction(
                nameof(GetAll),
                new { id = created.Id },
                created);
        }
    }
}
