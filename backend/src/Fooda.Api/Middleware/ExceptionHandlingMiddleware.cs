using System.Text.Json;
using Fooda.Application.Common.Exceptions;

namespace Fooda.Api.Middleware;

/// <summary>
/// Translates Application-layer exceptions into the same HTTP status codes/JSON shapes the
/// Laravel app produced: FluentValidation failures mirror Laravel's default `ValidationException`
/// rendering (`{message, errors}` at 422); the rest reuse the `{status, message, data}` envelope
/// that the `ApiResponse` trait's `error()` helper produced.
/// </summary>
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
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object body;

        switch (exception)
        {
            case ValidationException validationException:
                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                body = new { message = "The given data was invalid.", errors = validationException.Errors };
                break;

            case AuthenticationException authenticationException:
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                body = new { status = false, message = authenticationException.Message, data = (object?)null };
                break;

            case NotFoundException notFoundException:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                body = new { status = false, message = notFoundException.Message, data = (object?)null };
                break;

            case ConflictException conflictException:
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                body = new { status = false, message = conflictException.Message, data = (object?)null };
                break;

            case Fooda.Domain.Exceptions.DomainException domainException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                body = new { status = false, message = domainException.Message, data = (object?)null };
                break;

            default:
                _logger.LogError(exception, "Unhandled exception while processing {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                body = new { status = false, message = "Something went wrong.", data = (object?)null };
                break;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        }));
    }
}
