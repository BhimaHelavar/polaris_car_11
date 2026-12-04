using Car.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Infrastructure;

public static class DatabaseSeeding
{
    /// <summary>Runs every <see cref="IDataSeeder"/> in order, saving after each. Call only in Development.</summary>
    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        foreach (var seeder in scope.ServiceProvider.GetServices<IDataSeeder>().OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(db, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
