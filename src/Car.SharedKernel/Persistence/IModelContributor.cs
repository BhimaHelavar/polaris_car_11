using Microsoft.EntityFrameworkCore;

namespace Car.SharedKernel.Persistence;

/// <summary>
/// Open/closed: a slice adds its own tables by registering a contributor.
/// The database context never changes when a slice is added.
/// </summary>
public interface IModelContributor
{
    void Configure(ModelBuilder modelBuilder);
}
