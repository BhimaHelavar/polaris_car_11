using Car.Application.Abstractions;
using Car.Domain.Activity;
using Car.Domain.Common;
using Car.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Activity;

/// <summary>
/// History and notifications that match the seeded CARs: each CAR gets a "Created" row, one row per stage
/// it passed through, and an owner row. Runs after Raise because it reads the CARs.
/// </summary>
public sealed class ActivitySeeder : IDataSeeder
{
    private static readonly CarStatus[] Path =
    [
        CarStatus.Draft,
        CarStatus.Open,
        CarStatus.Containment,
        CarStatus.RootCauseAnalysis,
        CarStatus.CorrectiveAction,
        CarStatus.Verification,
        CarStatus.Closed,
    ];

    public int Order => 40;

    public async Task SeedAsync(IAppDbContext db, CancellationToken cancellationToken)
    {
        var cars = await db.Set<CarRequest>().OrderBy(c => c.Number).ToListAsync(cancellationToken);

        if (!await db.Set<CarHistoryEntry>().AnyAsync(cancellationToken))
        {
            foreach (var car in cars)
            {
                AddHistory(db, car);
            }
        }

        if (!await db.Set<Notification>().AnyAsync(cancellationToken))
        {
            foreach (var car in cars)
            {
                AddNotifications(db, car);
            }
        }
    }

    private static void AddHistory(IAppDbContext db, CarRequest car)
    {
        var at = car.CreatedAt;
        Row(db, car, at, SeedUsers.Asha.Id, "Created", null, null, null, "CAR raised");

        CarStatus[] reached;
        if (car.Status == CarStatus.Cancelled)
        {
            reached = [CarStatus.Draft, CarStatus.Open];
        }
        else
        {
            reached = [.. Path.Take(Array.IndexOf(Path, car.Status) + 1)];
        }

        for (var i = 1; i < reached.Length; i++)
        {
            at = at.AddDays(1);
            var by = i == 1 ? SeedUsers.Asha.Id : reached[i] == CarStatus.Closed ? SeedUsers.Meera.Id : car.OwnerId ?? SeedUsers.Meera.Id;
            Row(db, car, at, by, "StatusChanged", "Status", reached[i - 1].ToString(), reached[i].ToString(), null);

            if (i == 1 && car.OwnerId is not null)
            {
                Row(db, car, at.AddHours(1), SeedUsers.Meera.Id, "OwnerChanged", "Owner", null, car.OwnerId, null);
            }
        }

        if (car.Status == CarStatus.Cancelled)
        {
            Row(db, car, at.AddDays(1), SeedUsers.Meera.Id, "StatusChanged", "Status", CarStatus.Open.ToString(), CarStatus.Cancelled.ToString(), "Duplicate");
        }
    }

    private static void AddNotifications(IAppDbContext db, CarRequest car)
    {
        var isFinished = car.Status is CarStatus.Closed or CarStatus.Cancelled;
        var at = car.CreatedAt.AddDays(1);

        if (car.OwnerId is not null)
        {
            Note(db, car, car.OwnerId, "You were assigned " + car.Number, at, isFinished);
        }

        if (car.Status != CarStatus.Draft)
        {
            Note(db, car, car.InitiatorId, car.Number + " is now " + car.Status, at.AddDays(1), isFinished);
        }
    }

    private static void Row(IAppDbContext db, CarRequest car, DateTimeOffset at, string userId, string action, string? field, string? oldValue, string? newValue, string? comment)
    {
        db.Set<CarHistoryEntry>().Add(new CarHistoryEntry
        {
            Id = Guid.NewGuid(),
            CarId = car.Id,
            At = at,
            UserId = userId,
            Action = action,
            Field = field,
            OldValue = oldValue,
            NewValue = newValue,
            Comment = comment,
        });
    }

    private static void Note(IAppDbContext db, CarRequest car, string userId, string message, DateTimeOffset at, bool isRead)
    {
        db.Set<Notification>().Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CarId = car.Id,
            Message = message,
            CreatedAt = at,
            IsRead = isRead,
        });
    }
}
