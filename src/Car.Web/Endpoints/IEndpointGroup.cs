namespace Car.Web.Endpoints;

/// <summary>
/// One class per slice maps that slice's routes on the shared, authenticated <c>/api/v1</c> group.
/// Classes are discovered automatically, so Program.cs never changes when a slice adds routes.
/// </summary>
public interface IEndpointGroup
{
    void Map(RouteGroupBuilder api);
}

/// <summary>
/// For the few routes that must work without a session (sign-in). They live outside <c>/api</c> on purpose,
/// and each route says <c>AllowAnonymous</c> or <c>RequireAuthorization</c> itself.
/// </summary>
public interface IAnonymousEndpointGroup
{
    void Map(IEndpointRouteBuilder app);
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

    public static void MapAnonymousEndpointGroups(this IEndpointRouteBuilder app)
    {
        var groups = typeof(IAnonymousEndpointGroup).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IAnonymousEndpointGroup).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .Select(t => (IAnonymousEndpointGroup)Activator.CreateInstance(t)!);

        foreach (var group in groups)
        {
            group.Map(app);
        }
    }
}
