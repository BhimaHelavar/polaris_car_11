using Car.Evidence.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Evidence.Infrastructure;

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> entity)
    {
        entity.ToTable("Attachments");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CarId);
        entity.HasIndex(e => e.StoredName).IsUnique();
        entity.Property(e => e.FileName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StoredName).HasMaxLength(32).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UploadedBy).HasMaxLength(64).IsRequired();
        // SQLite cannot order by DateTimeOffset, so store it as Unix milliseconds (UTC).
        entity.Property(e => e.UploadedAt).HasConversion(
            value => value.ToUnixTimeMilliseconds(),
            value => DateTimeOffset.FromUnixTimeMilliseconds(value));
    }
}
