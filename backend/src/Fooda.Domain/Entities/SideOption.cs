using Fooda.Domain.Common;

namespace Fooda.Domain.Entities;

public class SideOption : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Image { get; set; }
}
