using Car.Application.Dashboard;
using Car.Application.Messaging;
using Car.Web.Infrastructure;

namespace Car.Web.Endpoints.Dashboard;

public sealed class DashboardEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet(
                "/dashboard",
                async (ICommandHandler<GetDashboardQuery, DashboardSummary> handler, CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(new GetDashboardQuery(), cancellationToken);
                    return result.ToHttpResult(summary => Results.Ok(summary));
                })
            .WithTags("Dashboard");
    }
}
