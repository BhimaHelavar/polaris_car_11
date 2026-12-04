namespace Car.Web.Endpoints.Access;

/// <summary>Owner of the Access slice maps its routes here. Keep handlers thin: call one use case.</summary>
public sealed class AccessEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/access/ping", () => Results.Ok(new { slice = "Access" })).WithTags("Access");
    }
}
