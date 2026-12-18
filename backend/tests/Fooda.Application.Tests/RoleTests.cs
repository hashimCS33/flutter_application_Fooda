using System.Reflection;
using Fooda.Api.Controllers;
using Fooda.Application.Features.Users.Commands.UpdateUserRole;
using Fooda.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Fooda.Application.Tests;

public class RoleTests
{
    [Fact]
    public void New_user_is_a_customer()
    {
        Assert.Equal(UserRoles.Customer, new User().Role);
    }

    [Theory]
    [InlineData("Admin", true)]
    [InlineData("Customer", true)]
    [InlineData("admin", false)]
    [InlineData("Owner", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public async Task Only_known_roles_are_accepted(string? role, bool valid)
    {
        var result = await new UpdateUserRoleCommandValidator().ValidateAsync(new UpdateUserRoleCommand(1, role!));

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Role_management_is_for_admins_only()
    {
        var authorize = typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.Equal(UserRoles.Admin, authorize?.Roles);
        Assert.DoesNotContain(typeof(AdminController).GetMethods(), m => m.GetCustomAttribute<AllowAnonymousAttribute>() is not null);
    }
}
