namespace Car.Web.Endpoints.Workflow;

/// <summary>Owner of the Workflow slice maps its routes here. Keep handlers thin: call one use case.</summary>
public sealed class WorkflowEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/workflow/ping", () => Results.Ok(new { slice = "Workflow" })).WithTags("Workflow");
    }
}
