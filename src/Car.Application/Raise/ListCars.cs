using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Raise;

/// <summary>Status and Search are optional filters; Mine limits the list to CARs I raised or own.</summary>
public sealed record ListCarsQuery(string? Status, string? Search, bool Mine);

public sealed record CarListItem(Guid Id, string Number, string Title, string Status, string Severity, DateOnly? DueDate, DateTimeOffset CreatedAt);

public sealed class ListCarsHandler(IAppDbContext db, ICurrentUser user)
    : ICommandHandler<ListCarsQuery, IReadOnlyList<CarListItem>>
{
    private const int MaxRows = 200;

    public async Task<Result<IReadOnlyList<CarListItem>>> HandleAsync(ListCarsQuery query, CancellationToken cancellationToken)
    {
        var cars = db.Set<CarRequest>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!Enum.TryParse<CarStatus>(query.Status, out var status))
            {
                return Result.Failure<IReadOnlyList<CarListItem>>(Error.Validation("raise.status", "Unknown status."));
            }

            cars = cars.Where(c => c.Status == status);
        }

        if (query.Mine)
        {
            var me = user.Id;
            cars = cars.Where(c => c.InitiatorId == me || c.OwnerId == me);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            cars = cars.Where(c => c.Title.Contains(term) || c.Number.Contains(term));
        }

        var rows = await cars
            .OrderByDescending(c => c.Number)
            .Take(MaxRows)
            .Select(c => new CarListItem(c.Id, c.Number, c.Title, c.Status.ToString(), c.Severity, c.DueDate, c.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<CarListItem>>(rows);
    }
}
