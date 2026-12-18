using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.Property(c => c.Name).IsRequired().HasMaxLength(255);
        builder.Property(c => c.Image).HasMaxLength(500);

        var seededAt = new DateTime(2026, 7, 28, 0, 34, 12, DateTimeKind.Utc);

        builder.HasData(
            new Category { Id = 1, Name = "Burgers", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Category { Id = 2, Name = "Drinks", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt },
            new Category { Id = 3, Name = "Sides", CreatedAtUtc = seededAt, UpdatedAtUtc = seededAt });
    }
}
