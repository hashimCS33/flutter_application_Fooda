using Fooda.Domain.Common;

namespace Fooda.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Image { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
