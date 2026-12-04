using Microsoft.EntityFrameworkCore;

namespace Car.SharedKernel.Persistence;

/// <summary>
/// One database, one transaction per request. Every slice owns its tables through an
/// <see cref="IModelContributor"/> and reads them with <c>Set&lt;T&gt;()</c>.
/// </summary>
public sealed class CarDbContext(
    DbContextOptions<CarDbContext> options,
    IEnumerable<IModelContributor> contributors)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var contributor in contributors)
        {
            contributor.Configure(modelBuilder);
        }
    }
}
