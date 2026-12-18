using System.Security.Claims;
using Fooda.Application.Common.Interfaces;
using Fooda.Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Api.Common;

/// <summary>
/// Tokens live for days, so an admin claim is checked against the database on every request:
/// a demoted or deleted admin loses access at once. Other tokens cost no query.
/// </summary>
public static class CurrentRoleCheck
{
    public static async Task DropStaleAdminRole(TokenValidatedContext context)
    {
        if (context.Principal?.Identity is not ClaimsIdentity identity
            || !context.Principal.IsInRole(UserRoles.Admin))
        {
            return;
        }

        var database = context.HttpContext.RequestServices.GetRequiredService<IApplicationDbContext>();

        var stillAdmin = int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId)
            && await database.Users.AnyAsync(
                u => u.Id == userId && u.Role == UserRoles.Admin, context.HttpContext.RequestAborted);

        if (!stillAdmin)
        {
            foreach (var claim in identity.FindAll(identity.RoleClaimType).ToList())
            {
                identity.RemoveClaim(claim);
            }
        }
    }
}
