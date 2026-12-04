namespace Car.Web.Endpoints.Evidence;

/// <summary>Owner of the Evidence slice maps its routes here. Keep handlers thin: call one use case.</summary>
public sealed class EvidenceEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/evidence/ping", () => Results.Ok(new { slice = "Evidence" })).WithTags("Evidence");
    }
}
