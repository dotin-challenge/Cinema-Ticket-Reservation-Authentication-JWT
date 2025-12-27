using System.Security.Claims;
using CinemaReservation.DTOs.Screening;
using CinemaReservation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaReservation.Controllers;

[ApiController]
[Route("api/screenings")]
public class ScreeningsController : ControllerBase
{
    private readonly IScreeningService _screeningService;

    public ScreeningsController(IScreeningService screeningService)
    {
        _screeningService = screeningService;
    }

    [HttpPost]
    [Authorize(Policy = "AdminWithScreeningsWrite")]
    [ProducesResponseType(typeof(ScreeningResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateScreeningRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue("sub")!);
        var screening = await _screeningService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetAll), new { id = screening.Id }, screening);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<ScreeningResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var screenings = await _screeningService.GetAllAsync();
        return Ok(screenings);
    }
}
