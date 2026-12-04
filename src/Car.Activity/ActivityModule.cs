using Car.Activity.Features;
using Car.SharedKernel.Messaging;
using Car.SharedKernel.Modules;
using Car.SharedKernel.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Activity;

public sealed class ActivityModule : IModule
{
    public string Name => "Activity";

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IModelContributor, ActivityModelContributor>();
        services.AddScoped<IActivityRecorder, ActivityRecorder>();
    }

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
        api.MapGet("/activity/ping", () => Results.Ok(new { slice = Name })).WithTags(Name);
    }
}
