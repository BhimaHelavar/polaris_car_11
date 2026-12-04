using Car.Domain.Activity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Persistence.Configurations;

public sealed class CarHistoryEntryConfiguration : IEntityTypeConfiguration<CarHistoryEntry>
{
    public void Configure(EntityTypeBuilder<CarHistoryEntry> entity)
    {
        entity.ToTable("CarHistory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CarId);
        // SQLite cannot order by DateTimeOffset, so store it as Unix milliseconds (UTC).
        entity.Property(e => e.At).HasConversion(
            value => value.ToUnixTimeMilliseconds(),
            value => DateTimeOffset.FromUnixTimeMilliseconds(value));
        entity.Property(e => e.UserId).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Field).HasMaxLength(64);
        entity.Property(e => e.OldValue).HasMaxLength(200);
        entity.Property(e => e.NewValue).HasMaxLength(200);
        entity.Property(e => e.Comment).HasMaxLength(1000);
    }
}
