using Car.Domain.Activity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Activity;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> entity)
    {
        entity.ToTable("Notifications");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.UserId);
        entity.Property(e => e.CreatedAt).HasConversion(
            value => value.ToUnixTimeMilliseconds(),
            value => DateTimeOffset.FromUnixTimeMilliseconds(value));
        entity.Property(e => e.UserId).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Message).HasMaxLength(300).IsRequired();
    }
}
