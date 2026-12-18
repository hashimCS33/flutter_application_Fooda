using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using Fooda.Api.Controllers;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Domain.Entities;
using Fooda.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Fooda.Application.Tests;

public class AdminUsersTests
{
    private sealed class NoFiles : IFileStorageService
    {
        public Task<string> SaveAsync(IUploadedFile file, string folder, CancellationToken cancellationToken) => throw new NotSupportedException();
        public void Delete(string? relativePath) => throw new NotSupportedException();
        public string BuildPublicUrl(string? relativePath) => $"http://files/{relativePath}";
    }

    private static string? RoleClaim(User user)
    {
        var generator = new JwtTokenGenerator(Options.Create(new JwtOptions { Secret = new string('s', 32) }));
        var token = new JwtSecurityTokenHandler().ReadJwtToken(generator.GenerateToken(user));

        return token.Claims.SingleOrDefault(c => c.Type == "role")?.Value;
    }

    [Fact]
    public void Admin_token_carries_the_admin_role()
    {
        Assert.Equal("Admin", RoleClaim(new User { Email = "a@example.com", Role = UserRoles.Admin }));
    }

    [Fact]
    public void Customer_token_carries_the_customer_role()
    {
        Assert.Equal("Customer", RoleClaim(new User { Email = "u@example.com" }));
    }

    [Fact]
    public void Users_endpoints_are_for_admins_only()
    {
        var authorize = typeof(UserController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.Equal("Admin", authorize?.Roles);
        Assert.DoesNotContain(typeof(UserController).GetMethods(), m => m.GetCustomAttribute<AllowAnonymousAttribute>() is not null);
    }

    [Fact]
    public void Admin_view_of_a_user_leaves_out_secrets()
    {
        var dto = new User { Name = "Sara", Visa = "4111", PasswordHash = "hash", Image = "users/a.png" }.ToAdminDto(new NoFiles());

        Assert.Equal("Sara", dto.Name);
        Assert.Equal("http://files/users/a.png", dto.ImageUrl);
        Assert.DoesNotContain(dto.GetType().GetProperties(), p => p.Name is "Visa" or "PasswordHash");
    }
}
