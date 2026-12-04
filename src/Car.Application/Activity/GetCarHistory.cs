using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Activity;
using Car.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Activity;

/// <summary>Reference use case: copy this shape for your own slice.</summary>
public sealed record GetCarHistoryQuery(Guid CarId);

public sealed record HistoryItem(
    DateTimeOffset At,
    string UserId,
    string Action,
    string? Field,
    string? OldValue,
    string? NewValue,
    string? Comment);

public sealed class GetCarHistoryHandler(IAppDbContext db)
    : ICommandHandler<GetCarHistoryQuery, IReadOnlyList<HistoryItem>>
{
    public async Task<Result<IReadOnlyList<HistoryItem>>> HandleAsync(
        GetCarHistoryQuery query,
        CancellationToken cancellationToken)
    {
        var items = await db.Set<CarHistoryEntry>()
            .Where(e => e.CarId == query.CarId)
            .OrderBy(e => e.At)
            .Select(e => new HistoryItem(e.At, e.UserId, e.Action, e.Field, e.OldValue, e.NewValue, e.Comment))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<HistoryItem>>(items);
    }
}
