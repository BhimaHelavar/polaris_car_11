using Car.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Persistence;

/// <summary>
/// One database, one transaction per request. Table mappings are picked up automatically from
/// every <see cref="IEntityTypeConfiguration{TEntity}"/> in this assembly, so a slice owner adds a
/// configuration class and never edits this file.
/// </summary>
public sealed class CarDbContext(DbContextOptions<CarDbContext> options) : DbContext(options), IAppDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CarDbContext).Assembly);
    }
}
