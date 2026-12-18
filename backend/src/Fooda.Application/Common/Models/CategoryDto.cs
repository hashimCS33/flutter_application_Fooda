namespace Fooda.Application.Common.Models;

/// <summary>Shared projection for Category, reused across catalog, favorites, cart and order features.</summary>
public class CategoryDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }
}
