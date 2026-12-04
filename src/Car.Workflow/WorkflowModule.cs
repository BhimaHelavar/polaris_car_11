using Car.SharedKernel.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Workflow;

public sealed class WorkflowModule : IModule
{
    public string Name => "Workflow";

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register this slice's handlers here with services.AddCommandHandler<...>().
    }

    public void MapEndpoints(IEndpointRouteBuilder api)
    {
        api.MapGet("/workflow/ping", () => Results.Ok(new { slice = Name })).WithTags(Name);
    }
}
