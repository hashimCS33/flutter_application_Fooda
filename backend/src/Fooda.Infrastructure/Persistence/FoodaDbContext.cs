using Fooda.Application.Common.Interfaces;
using Fooda.Domain.Common;
using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Infrastructure.Persistence;

public class FoodaDbContext : DbContext, IApplicationDbContext
{
    public FoodaDbContext(DbContextOptions<FoodaDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Topping> Toppings => Set<Topping>();

    public DbSet<SideOption> SideOptions => Set<SideOption>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PostgreSQL compares text case-sensitively; columns using this collation do not.
        modelBuilder.HasCollation("case_insensitive", locale: "und-u-ks-level2", provider: "icu", deterministic: false);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FoodaDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = now;
                entry.Entity.UpdatedAtUtc = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
