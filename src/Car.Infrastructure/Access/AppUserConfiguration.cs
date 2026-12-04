using Car.Domain.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Access;

public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> entity)
    {
        entity.ToTable("Users");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.UserName).IsUnique();
        entity.Property(e => e.Id).HasMaxLength(64);
        entity.Property(e => e.UserName).HasMaxLength(64).IsRequired();
        entity.Property(e => e.DisplayName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Role).HasMaxLength(32).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(200).IsRequired();
    }
}
