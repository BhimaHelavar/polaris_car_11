using Car.Application.Abstractions;
using Car.Domain.Activity;

namespace Car.Infrastructure.Activity;

/// <summary>
/// Adds a history row to the current unit of work. It does not save, so the row is written
/// in the same transaction as the change that caused it.
/// </summary>
public sealed class ActivityRecorder(IAppDbContext db, ICurrentUser user, TimeProvider clock) : IActivityRecorder
{
    public void Record(ActivityEntry entry)
    {
        db.Set<CarHistoryEntry>().Add(new CarHistoryEntry
        {
            Id = Guid.NewGuid(),
            CarId = entry.CarId,
            At = clock.GetUtcNow(),
            UserId = user.Id ?? "system",
            Action = entry.Action,
            Field = entry.Field,
            OldValue = entry.OldValue,
            NewValue = entry.NewValue,
            Comment = entry.Comment,
        });
    }

    public void Notify(string userId, Guid carId, string message)
    {
        db.Set<Notification>().Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CarId = carId,
            Message = message,
            CreatedAt = clock.GetUtcNow(),
        });
    }
}
