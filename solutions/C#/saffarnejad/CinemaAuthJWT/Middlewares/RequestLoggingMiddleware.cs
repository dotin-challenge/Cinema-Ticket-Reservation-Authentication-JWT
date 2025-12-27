namespace CinemaAuthJWT.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var startTime = DateTime.UtcNow;

            try
            {
                await _next(context);
            }
            finally
            {
                var endTime = DateTime.UtcNow;
                var duration = endTime - startTime;

                var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var userRole = context.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                var userScope = context.User.FindFirst("scope")?.Value;

                _logger.LogInformation("Request: {Method} {Path} responded {StatusCode} in {Duration}ms. UserId: {UserId}, Role: {Role}, Scope: {Scope}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    duration.TotalMilliseconds,
                    userId ?? "anonymous",
                    userRole ?? "none",
                    userScope ?? "none");
            }
        }
    }
}