namespace Fooda.Application.Common.Models;

/// <summary>Mirrors the fields returned for `$request->user()` (password/remember_token hidden).</summary>
public class UserDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string? Phone { get; init; }

    public string? Image { get; init; }

    public string? Address { get; init; }

    public string? Visa { get; init; }

    public string? ImageUrl { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
