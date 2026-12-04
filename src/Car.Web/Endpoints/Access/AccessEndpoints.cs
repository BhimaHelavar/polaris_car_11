using Car.Application.Abstractions;
using Car.Application.Access;
using Car.Application.Messaging;
using Car.Web.Infrastructure;

namespace Car.Web.Endpoints.Access;

/// <summary>Signed-in routes of the Access slice (under /api/v1).</summary>
public sealed class AccessEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet(
                "/me",
                async (ICommandHandler<GetMeQuery, UserRef> handler, CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new GetMeQuery(), cancellationToken)).ToHttpResult(user => Results.Ok(user)))
            .WithTags("Access");

        api.MapGet(
                "/users",
                async (ICommandHandler<ListAssignableUsersQuery, IReadOnlyList<UserRef>> handler, CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new ListAssignableUsersQuery(), cancellationToken)).ToHttpResult(users => Results.Ok(users)))
            .RequireAuthorization(Policies.Owner)
            .WithTags("Access");
    }
}
