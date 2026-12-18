using System.Security.Claims;
using Fooda.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Fooda.Infrastructure.Identity;

/// <summary>Resolves the authenticated user's id from the current HTTP request's JWT claims.</summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");

            return int.TryParse(value, out var id) ? id : null;
        }
    }
}
