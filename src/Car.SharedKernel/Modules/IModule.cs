using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.SharedKernel.Modules;

/// <summary>
/// Module (plugin) pattern. Each slice is one module that registers its own services and
/// endpoints, so the host never needs to know a slice's internals and slices never know each other.
/// </summary>
public interface IModule
{
    string Name { get; }

    void ConfigureServices(IServiceCollection services, IConfiguration configuration);

    /// <summary>Maps the slice's endpoints on the shared, authenticated <c>/api/v1</c> group.</summary>
    void MapEndpoints(IEndpointRouteBuilder api);
}
