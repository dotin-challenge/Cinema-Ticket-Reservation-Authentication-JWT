using System.Net;
using System.Text.Json;
using CinemaReservationSystem.Domain.Exceptions;

namespace CinemaReservationSystem.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log error without sensitive details
            _logger.LogError("An error occurred while processing the request. Path: {Path}, Method: {Method}", 
                context.Request.Path, context.Request.Method);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var message = "An error occurred while processing your request";

        switch (exception)
        {
            case NotFoundException:
                code = HttpStatusCode.NotFound;
                message = "Resource not found";
                break;
                
            case ValidationException validationEx:
                code = HttpStatusCode.BadRequest;
                var validationResult = JsonSerializer.Serialize(new 
                { 
                    message = "Validation failed",
                    errors = validationEx.Errors
                });
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)code;
                return context.Response.WriteAsync(validationResult);
                
            case UnauthorizedException:
            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                // Generic message to avoid leaking auth details
                message = "Authentication failed";
                break;
                
            case BusinessRuleException businessEx:
                code = HttpStatusCode.BadRequest;
                message = businessEx.Message;
                break;
                
            case InvalidOperationException invalidOpEx:
                code = HttpStatusCode.BadRequest;
                message = invalidOpEx.Message;
                break;
                
            default:
                // Don't expose internal error details
                code = HttpStatusCode.InternalServerError;
                message = "An error occurred while processing your request";
                break;
        }

        var result = JsonSerializer.Serialize(new { message });
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;
        return context.Response.WriteAsync(result);
    }
}

