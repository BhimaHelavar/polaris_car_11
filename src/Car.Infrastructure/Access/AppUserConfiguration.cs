using Car.Domain.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Access;

public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> entity)
    {
        entity.ToTable("Users");
        entity.HasKey(u => u.Id);
        entity.Property(u => u.Id).HasMaxLength(32);
        entity.HasIndex(u => u.UserName).IsUnique();
        entity.Property(u => u.UserName).HasMaxLength(64).IsRequired();
        entity.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        entity.Property(u => u.Role).HasMaxLength(32).IsRequired();
        entity.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
    }
}
