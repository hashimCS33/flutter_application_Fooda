namespace Fooda.Application.Common.Models;

public class SideOptionDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Price { get; init; } = "0.00";

    public string? ImageUrl { get; init; }
}
