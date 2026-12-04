using Car.Application.Messaging;
using Car.Application.Raise;
using Car.Web.Infrastructure;

namespace Car.Web.Endpoints.Raise;

public sealed record CarBody(string? Title, string? Description, string? Severity, DateOnly? DueDate)
{
    public CarInput ToInput() => new(Title, Description, Severity, DueDate);
}

/// <summary>Raise slice routes: list, view, raise and edit a CAR. Handlers stay thin: one use case per route.</summary>
public sealed class RaiseEndpoints : IEndpointGroup
{
    public void Map(RouteGroupBuilder api)
    {
        api.MapGet("/raise/ping", () => Results.Ok(new { slice = "Raise" })).WithTags("Raise");

        api.MapGet(
                "/cars",
                async (
                    string? status,
                    string? search,
                    bool? mine,
                    ICommandHandler<ListCarsQuery, IReadOnlyList<CarListItem>> handler,
                    CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new ListCarsQuery(status, search, mine ?? false), cancellationToken))
                        .ToHttpResult(items => Results.Ok(items)))
            .WithTags("Raise");

        api.MapGet(
                "/cars/{id:guid}",
                async (Guid id, ICommandHandler<GetCarQuery, CarDetails> handler, CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new GetCarQuery(id), cancellationToken)).ToHttpResult(car => Results.Ok(car)))
            .WithTags("Raise");

        api.MapPost(
                "/cars",
                async (CarBody body, ICommandHandler<CreateCarCommand, CreatedCar> handler, CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new CreateCarCommand(body.ToInput()), cancellationToken))
                        .ToHttpResult(created => Results.Created($"/api/v1/cars/{created.Id}", created)))
            .RequireAuthorization(Policies.Initiator)
            .WithTags("Raise");

        api.MapPut(
                "/cars/{id:guid}",
                async (Guid id, CarBody body, ICommandHandler<UpdateCarCommand, UpdatedCar> handler, CancellationToken cancellationToken) =>
                    (await handler.HandleAsync(new UpdateCarCommand(id, body.ToInput()), cancellationToken))
                        .ToHttpResult(updated => Results.Ok(updated)))
            .RequireAuthorization(Policies.Initiator)
            .WithTags("Raise");
    }
}
