using Car.Domain.Raise;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car.Infrastructure.Raise;

public sealed class CarNumberCounterConfiguration : IEntityTypeConfiguration<CarNumberCounter>
{
    public void Configure(EntityTypeBuilder<CarNumberCounter> entity)
    {
        entity.ToTable("CarNumberCounter");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
    }
}
