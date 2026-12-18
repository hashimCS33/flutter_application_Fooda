using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class ToppingConfiguration : IEntityTypeConfiguration<Topping>
{
    public void Configure(EntityTypeBuilder<Topping> builder)
    {
        builder.ToTable("Toppings");

        builder.Property(t => t.Name).IsRequired().HasMaxLength(255);
        builder.Property(t => t.Price).HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(t => t.Image).HasMaxLength(500);

        var seededAt = new DateTime(2026, 7, 28, 0, 34, 12, DateTimeKind.Utc);

        builder.HasData(
            new Topping { Id = 1, Name = "Extra Cheese", Price = 0.99m, Image = "toppings/Extra_Cheese.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Topping { Id = 2, Name = "Bacon", Price = 0.99m, Image = "toppings/Bacon.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Topping { Id = 3, Name = "Jalapenos", Price = 0.99m, Image = "toppings/Jalapenos.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Topping { Id = 4, Name = "Onions", Price = 0.99m, Image = "toppings/onion.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Topping { Id = 5, Name = "Pickles", Price = 0.99m, Image = "toppings/pickles.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Topping { Id = 6, Name = "Salad", Price = 0.99m, Image = "toppings/salad.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt });
    }
}
