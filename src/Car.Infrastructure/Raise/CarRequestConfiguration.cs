using Car.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Raise;

/// <summary>Table mapping for the shared CAR. Raise owns this file, so a schema change is one owner's decision.</summary>
public sealed class CarRequestConfiguration : IEntityTypeConfiguration<CarRequest>
{
    public void Configure(EntityTypeBuilder<CarRequest> entity)
    {
        entity.ToTable("Cars");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Number).IsUnique();
        entity.HasIndex(e => e.Status);
        entity.HasIndex(e => e.OwnerId);
        entity.Property(e => e.Number).HasMaxLength(16).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.Severity).HasMaxLength(16).IsRequired();
        entity.Property(e => e.InitiatorId).HasMaxLength(64).IsRequired();
        entity.Property(e => e.OwnerId).HasMaxLength(64);
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(32);
        entity.Property(e => e.CreatedAt).HasConversion(
            value => value.ToUnixTimeMilliseconds(),
            value => DateTimeOffset.FromUnixTimeMilliseconds(value));
    }
}
