namespace Car.Application.Abstractions;

/// <summary>
/// The data access the use cases need. Implemented by Infrastructure.
/// <c>Set&lt;T&gt;()</c> keeps this interface stable, so adding a table never edits shared code.
/// </summary>
public interface IAppDbContext
{
    Microsoft.EntityFrameworkCore.DbSet<T> Set<T>()
        where T : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
