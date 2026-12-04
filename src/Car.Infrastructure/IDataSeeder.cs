namespace Car.Infrastructure;

/// <summary>
/// Adds demo data after the database exists. Run by <see cref="DatabaseInitializer"/> in Development and Testing only.
/// Seeders must be idempotent (safe to run twice).
/// </summary>
public interface IDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken);
}
