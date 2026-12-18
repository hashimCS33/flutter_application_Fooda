using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");

        builder.Property(c => c.Spicy).HasPrecision(3, 2);

        builder.HasOne(c => c.User)
            .WithMany(u => u.CartItems)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Product)
            .WithMany()
            .HasForeignKey(c => c.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Toppings)
            .WithMany()
            .UsingEntity(j => j.ToTable("CartItemToppings"));

        builder.HasMany(c => c.SideOptions)
            .WithMany()
            .UsingEntity(j => j.ToTable("CartItemSideOptions"));
    }
}
