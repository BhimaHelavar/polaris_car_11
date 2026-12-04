using Car.Application.Abstractions;

namespace Car.Infrastructure;

/// <summary>
/// One per slice that has starting data (development only). Discovered automatically and run in
/// <see cref="Order"/>. A seeder must be safe to run twice: check whether its table already has rows.
/// A seeder may only use its own slice's types, the shared <c>CarRequest</c>, and <c>SeedUsers</c>.
/// </summary>
public interface IDataSeeder
{
    int Order { get; }

    Task SeedAsync(IAppDbContext db, CancellationToken cancellationToken);
}
