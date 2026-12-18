using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.Property(p => p.Name).IsRequired().HasMaxLength(255);
        builder.Property(p => p.Description).HasColumnType("text");
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.Rating).HasPrecision(2, 1).HasDefaultValue(0m);
        builder.Property(p => p.Image).HasMaxLength(500);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        var seededAt = new DateTime(2026, 7, 28, 0, 34, 12, DateTimeKind.Utc);

        builder.HasData(
            new
            {
                Id = 1, Name = "Classic Burger",
                Description = "Juicy beef patty with lettuce, tomato and our signature sauce.",
                Price = 5.99m, Image = "products/classic-burger.png", Rating = 4.5m, CategoryId = 1,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            },
            new
            {
                Id = 2, Name = "Cheese Burger",
                Description = "Classic burger topped with melted cheddar cheese.",
                Price = 6.99m, Image = "products/cheese-burger.png", Rating = 4.7m, CategoryId = 1,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            },
            new
            {
                Id = 3, Name = "Soda",
                Description = "Chilled fizzy soft drink.",
                Price = 1.99m, Image = "products/soda.png", Rating = 4.0m, CategoryId = 2,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            },
            new
            {
                Id = 4, Name = "French Fries",
                Description = "Crispy golden fries.",
                Price = 2.49m, Image = "products/french-fries.png", Rating = 4.3m, CategoryId = 3,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            },
            new
            {
                Id = 5, Name = "Lomito Sandwich",
                Description = "Grilled pork loin with ham and barbecue sauce.",
                Price = 5.99m, Image = "products/Lomito_Pork_Loin_Ham_Barbecue_PNG.png", Rating = 4.6m, CategoryId = 1,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            },
            new
            {
                Id = 6, Name = "Pepsi",
                Description = "Chilled Pepsi soda.",
                Price = 1.49m, Image = "products/PEPSI-removebg.png", Rating = 4.2m, CategoryId = 2,
                CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt,
            });
    }
}
