using CinemaReservation.Application.Screenings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CinemaReservation.API.Controllers;

[ApiController]
[Route("api/screenings")]
public class ScreeningsController : ControllerBase
{
    private readonly ScreeningService _service;

    public ScreeningsController(ScreeningService service) => _service = service;

    [HttpGet]

	[SwaggerOperation(
					  Summary = "Screening ",
					  Description = "Screening get all ",
					  OperationId = "Screening",
					  Tags = new[] { "ScreeningsController" })
	]
	public ActionResult<IEnumerable<ScreeningResponse>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpPost]
    [Authorize(Policy = Authorization.Policies.ScreeningsCreate)]
	[SwaggerOperation(
					  Summary = "CreateScreening ",
					  Description = "CreateScreening ",
					  OperationId = "CreateScreening",
					  Tags = new[] { "ScreeningsController" })
	]
	public IActionResult Create([FromBody] CreateScreeningRequest req)
    {
        var s = _service.Create(req);
        return Created($"/api/screenings/{s.Id}", s);
    }
}