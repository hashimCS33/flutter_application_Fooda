namespace Fooda.Application.Common.Models;

/// <summary>Another user as an admin sees them. Leaves out Visa, unlike <see cref="UserDto"/>.</summary>
public class AdminUserDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string? Phone { get; init; }

    public string? Image { get; init; }

    public string? ImageUrl { get; init; }

    public string? Address { get; init; }

    public string Role { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
