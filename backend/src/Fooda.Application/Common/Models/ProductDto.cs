namespace Fooda.Application.Common.Models;

public class ProductDto
{
    public int Id { get; init; }

    public int CategoryId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string Price { get; init; } = "0.00";

    public string Rating { get; init; } = "0.0";

    public string? ImageUrl { get; init; }

    public CategoryDto? Category { get; init; }
}
