namespace Car.Web.Endpoints;

/// <summary>
/// One class per slice maps that slice's routes on the shared, authenticated <c>/api/v1</c> group.
/// Classes are discovered automatically, so Program.cs never changes when a slice adds routes.
/// </summary>
public interface IEndpointGroup
{
    void Map(RouteGroupBuilder api);
}

public static class EndpointGroupRegistration
{
    public static void MapEndpointGroups(this RouteGroupBuilder api)
    {
        var groups = typeof(IEndpointGroup).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IEndpointGroup).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .Select(t => (IEndpointGroup)Activator.CreateInstance(t)!);

        foreach (var group in groups)
        {
            group.Map(api);
        }
    }
}
