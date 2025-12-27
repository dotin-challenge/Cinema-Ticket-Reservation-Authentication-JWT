using CinemaReservation.Application.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace CinemaReservation.API.Controllers;



[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _service;

    public TicketsController(TicketService service) => _service = service;

    [HttpPost("reserve")]
    [Authorize(Policy = Authorization.Policies.TicketsReserve)]
	[SwaggerOperation(
					  Summary = "ReserveTicket ",
					  Description = "ReserveTicket ",
					  OperationId = "ReserveTicket",
					  Tags = new[] { "TicketsController" })
	]
	public ActionResult<ReserveTicketResponse> Reserve([FromBody] ReserveTicketRequest req)
    {
        try
        {
            var username = User.FindFirstValue(ClaimTypes.Name) ?? "unknown";
            var resp = _service.Reserve(username, req);
            return Ok(resp);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "screening_not_found" });
        }
        catch (InvalidOperationException ex) when (ex.Message.StartsWith("seat_already_reserved"))
        {
            var seat = ex.Message.Split(':').Last();
            return Conflict(new { error = "seat_already_reserved", seat });
        }
    }
}