namespace Fooda.Application.Common.Models;

/// <summary>Shared response shape for Register and Login (`{ user, token }`).</summary>
public record AuthResult(UserDto User, string Token);
