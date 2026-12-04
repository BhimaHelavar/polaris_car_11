using Car.Application.Activity;
using Car.Application.Messaging;
using Car.Web.Infrastructure;

namespace Car.Web.Endpoints.Activity;

public sealed class ActivityEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/activity/ping", () => Results.Ok(new { slice = "Activity" })).WithTags("Activity");

        api.MapGet(
                "/cars/{carId:guid}/history",
                async (
                    Guid carId,
                    ICommandHandler<GetCarHistoryQuery, IReadOnlyList<HistoryItem>> handler,
                    CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(new GetCarHistoryQuery(carId), cancellationToken);
                    return result.ToHttpResult(items => Results.Ok(items));
                })
            .WithTags("Activity");
    }
}
