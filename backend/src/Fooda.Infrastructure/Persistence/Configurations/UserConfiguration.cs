using Fooda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fooda.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", table => table.HasCheckConstraint(
            "CK_Users_Role", $"\"Role\" IN ('{string.Join("', '", UserRoles.All)}')"));

        builder.Property(u => u.Name).IsRequired().HasMaxLength(255);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(255).UseCollation("case_insensitive");
        builder.Property(u => u.Phone).HasMaxLength(20);
        builder.Property(u => u.Image).HasMaxLength(500);
        builder.Property(u => u.Address).HasMaxLength(255);
        builder.Property(u => u.Visa).HasMaxLength(255);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);

        builder.Property(u => u.Role).IsRequired().HasMaxLength(20).HasDefaultValue(UserRoles.Customer);

        builder.HasIndex(u => u.Email).IsUnique();
    }
}
