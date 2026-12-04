using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Raise;

public sealed record GetCarQuery(Guid Id);

public sealed record CarDetails(
    Guid Id,
    string Number,
    string Title,
    string Description,
    string Severity,
    string Status,
    DateOnly? DueDate,
    DateTimeOffset CreatedAt,
    string InitiatorName,
    string? OwnerName,
    bool CanEdit);

public sealed class GetCarHandler(IAppDbContext db, ICurrentUser user, IUserDirectory users)
    : ICommandHandler<GetCarQuery, CarDetails>
{
    public async Task<Result<CarDetails>> HandleAsync(GetCarQuery query, CancellationToken cancellationToken)
    {
        var car = await db.Set<CarRequest>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);
        if (car is null)
        {
            return Result.Failure<CarDetails>(RaiseErrors.NotFound());
        }

        var initiator = await users.FindAsync(car.InitiatorId, cancellationToken);
        var owner = car.OwnerId is null ? null : await users.FindAsync(car.OwnerId, cancellationToken);

        var open = car.Status is not (CarStatus.Closed or CarStatus.Cancelled);
        var allowed = user.Id == car.InitiatorId || user.IsInRole(Roles.Approver);

        return Result.Success(new CarDetails(
            car.Id,
            car.Number,
            car.Title,
            car.Description,
            car.Severity,
            car.Status.ToString(),
            car.DueDate,
            car.CreatedAt,
            initiator?.DisplayName ?? car.InitiatorId,
            car.OwnerId is null ? null : owner?.DisplayName ?? car.OwnerId,
            open && allowed));
    }
}
