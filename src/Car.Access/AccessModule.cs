using Car.SharedKernel.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Access;

public sealed class AccessModule : IModule
{
    public string Name => "Access";

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register this slice's handlers here with services.AddCommandHandler<...>().
    }

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
        api.MapGet("/access/ping", () => Results.Ok(new { slice = Name })).WithTags(Name);
    }
}
