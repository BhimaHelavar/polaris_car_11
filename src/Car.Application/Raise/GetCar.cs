using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Access;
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

public sealed class GetCarHandler(IAppDbContext db, ICurrentUser user)
    : ICommandHandler<GetCarQuery, CarDetails>
{
    public async Task<Result<CarDetails>> HandleAsync(GetCarQuery query, CancellationToken cancellationToken)
    {
        var car = await db.Set<CarRequest>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);
        if (car is null)
        {
            return Result.Failure<CarDetails>(RaiseErrors.NotFound());
        }

        var ids = new[] { car.InitiatorId, car.OwnerId ?? string.Empty };
        var names = await db.Set<AppUser>().AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.DisplayName, cancellationToken);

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
            names.GetValueOrDefault(car.InitiatorId, car.InitiatorId),
            car.OwnerId is null ? null : names.GetValueOrDefault(car.OwnerId, car.OwnerId),
            open && allowed));
    }
}
