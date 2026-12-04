using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Infrastructure.Workflow;

/// <summary>Register this slice's services here (for example <c>services.AddScoped&lt;IPort, Adapter&gt;()</c>).</summary>
public sealed class WorkflowModule : IInfrastructureModule
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
    }
}
