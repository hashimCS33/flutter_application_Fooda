using Fooda.Domain.Exceptions;

namespace Fooda.Domain.Entities;

using Fooda.Domain.Common;

public class Product : BaseEntity
{
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? Image { get; set; }

    public decimal Rating { get; set; }

    public ICollection<Favorite> FavoritedBy { get; set; } = new List<Favorite>();

    public static Product Create(int categoryId, string name, string? description, decimal price, string? image, decimal rating = 0)
    {
        if (price < 0)
        {
            throw new DomainException("Product price cannot be negative.");
        }

        return new Product
        {
            CategoryId = categoryId,
            Name = name,
            Description = description,
            Price = price,
            Image = image,
            Rating = rating,
        };
    }
}
