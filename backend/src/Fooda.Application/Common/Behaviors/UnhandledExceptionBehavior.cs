using MediatR;
using Microsoft.Extensions.Logging;

namespace Fooda.Application.Common.Behaviors;

/// <summary>Logs unhandled exceptions with request context, then rethrows for the API layer to translate.</summary>
public class UnhandledExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> _logger;

    public UnhandledExceptionBehavior(ILogger<UnhandledExceptionBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception ex) when (ex is not Exceptions.ValidationException
            and not Exceptions.NotFoundException
            and not Exceptions.AuthenticationException
            and not Exceptions.ConflictException
            and not Domain.Exceptions.DomainException)
        {
            var requestName = typeof(TRequest).Name;
            _logger.LogError(ex, "Unhandled exception for request {RequestName}", requestName);
            throw;
        }
    }
}
