namespace Fooda.Application.Common.Interfaces;

/// <summary>Exposes the authenticated user's id, resolved by Infrastructure from the JWT bearer token.</summary>
public interface ICurrentUserService
{
    int? UserId { get; }
}
