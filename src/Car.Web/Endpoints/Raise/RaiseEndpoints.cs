namespace Car.Web.Endpoints.Raise;

/// <summary>Owner of the Raise slice maps its routes here. Keep handlers thin: call one use case.</summary>
public sealed class RaiseEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/raise/ping", () => Results.Ok(new { slice = "Raise" })).WithTags("Raise");
    }
}
