using MediatR;

namespace Fooda.Application.Features.Auth.Commands.Logout;

/// <summary>
/// With stateless JWT bearer tokens there is no server-side session to revoke (unlike Laravel
/// Sanctum's `currentAccessToken()->delete()`); the client simply discards the token. This
/// command exists to keep the same `POST /logout` use case and response envelope.
/// </summary>
public record LogoutCommand : IRequest;
