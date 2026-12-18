namespace Fooda.Infrastructure.Persistence;

/// <summary>The "Admin" configuration section. Keep it in user-secrets or environment variables.</summary>
public class AdminSeedOptions
{
    public const string SectionName = "Admin";

    public string? Email { get; set; }

    /// <summary>Only used to create the account when no user has <see cref="Email"/>.</summary>
    public string? Password { get; set; }
}
