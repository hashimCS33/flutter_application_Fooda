using Fooda.Domain.Common;

namespace Fooda.Domain.Entities;

public class Favorite : BaseEntity
{
    public int UserId { get; set; }

    public User? User { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }
}
