using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Common.Interfaces;

/// <summary>
/// Application-defined persistence port. Infrastructure implements this with EF Core;
/// handlers depend only on this abstraction, never on a concrete DbContext.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }

    DbSet<Category> Categories { get; }

    DbSet<Product> Products { get; }

    DbSet<Topping> Toppings { get; }

    DbSet<SideOption> SideOptions { get; }

    DbSet<Favorite> Favorites { get; }

    DbSet<CartItem> CartItems { get; }

    DbSet<Order> Orders { get; }

    DbSet<OrderItem> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
