using Car.Domain.Evidence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Evidence;

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> entity)
    {
        entity.ToTable("Attachments");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CarId);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StoredName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UploadedBy).HasMaxLength(64).IsRequired();
        entity.Property(e => e.UploadedAt).HasConversion(
            value => value.ToUnixTimeMilliseconds(),
            value => DateTimeOffset.FromUnixTimeMilliseconds(value));
    }
}
