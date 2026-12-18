using Fooda.Domain.Entities;

namespace Fooda.Application.Common.Interfaces;

/// <summary>Issues bearer tokens, replacing Laravel Sanctum's personal access tokens.</summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
