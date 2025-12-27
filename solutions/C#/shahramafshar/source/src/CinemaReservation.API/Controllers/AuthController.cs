using CinemaReservation.Application.Auth;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;


namespace CinemaReservation.API.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
	private readonly AuthService _auth;

	public AuthController(AuthService auth) => _auth = auth;




	[SwaggerOperation(
					  Summary = "login ",
					  Description = "login for user ",
					  OperationId = "login user",
					  Tags = new[] { "AuthController" })
    ]

	[HttpPost("login")]
	public ActionResult<LoginResponse> Login([FromBody] Application.Auth.LoginRequest req)
	{
		try
		{
			var resp = _auth.Login(req);
			return Ok(resp);
		}
		catch (UnauthorizedAccessException)
		{
			return Unauthorized(new { error = "invalid_credentials" });
		}
	}

	[SwaggerOperation(
						Summary = "register ",
						Description = "register for user ",
						OperationId = "register user",
						Tags = new[] { "AuthController" })
     ]

	[HttpPost("register")]
	public IActionResult Register([FromBody] Application.Auth.RegisterRequest req)
	{
		try
		{
			var id = _auth.Register(req);
			return Created($"/api/users/{id}", new { userId = id });
		}
		catch (InvalidOperationException)
		{
			return Conflict(new { error = "username_exists" });
		}
	}
}
