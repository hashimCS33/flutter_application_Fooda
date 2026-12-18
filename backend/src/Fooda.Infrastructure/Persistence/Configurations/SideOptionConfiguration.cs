using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class SideOptionConfiguration : IEntityTypeConfiguration<SideOption>
{
    public void Configure(EntityTypeBuilder<SideOption> builder)
    {
        builder.ToTable("SideOptions");

        builder.Property(s => s.Name).IsRequired().HasMaxLength(255);
        builder.Property(s => s.Price).HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(s => s.Image).HasMaxLength(500);

        var seededAt = new DateTime(2026, 7, 28, 0, 34, 12, DateTimeKind.Utc);

        builder.HasData(
            new SideOption { Id = 1, Name = "Fries", Price = 1.49m, Image = "side_options/Fries.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new SideOption { Id = 2, Name = "Coleslaw", Price = 1.49m, Image = "side_options/Coleslaw.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new SideOption { Id = 3, Name = "Onion Rings", Price = 1.49m, Image = "side_options/Onion_Rings.png", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt });
    }
}
