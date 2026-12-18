namespace Fooda.Domain.Entities;

/// <summary>The values <see cref="User.Role"/> can hold. They are also the JWT role claim.</summary>
public static class UserRoles
{
    public const string Customer = "Customer";

    public const string Admin = "Admin";

    public static readonly IReadOnlyList<string> All = [Customer, Admin];
}
