using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Infrastructure;

/// <summary>
/// One per slice. Each slice registers its own services here (stores, file folders, background jobs),
/// so slice owners never edit <see cref="DependencyInjection"/>. Classes are discovered automatically.
/// </summary>
public interface IInfrastructureModule
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
