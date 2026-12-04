using Car.Application.Abstractions;
using Car.Domain.Common;
using Car.Domain.Raise;
using Car.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Raise;

/// <summary>Five synthetic CARs, one in each interesting state, and the number counter set to match.</summary>
public sealed class RaiseSeeder : IDataSeeder
{
    private static readonly DateTimeOffset Start = new(2026, 11, 18, 9, 0, 0, TimeSpan.Zero);

    public int Order => 20;

    public async Task SeedAsync(IAppDbContext db, CancellationToken cancellationToken)
    {
        if (!await db.Set<CarNumberCounter>().AnyAsync(cancellationToken))
        {
            db.Set<CarNumberCounter>().Add(new CarNumberCounter { Id = 1, LastNumber = 7 });
        }

        if (await db.Set<CarRequest>().AnyAsync(cancellationToken))
        {
            return;
        }

        db.Set<CarRequest>().AddRange(
            Make(3, "Duplicate request raised in error", "Raised twice by mistake; cancelled by the approver.", "Minor", 0, new DateOnly(2026, 11, 20), CarStatus.Cancelled, null),
            Make(4, "Wrong label on fuel line kit", "Kit shipped with the label of a different part number.", "Minor", 1, new DateOnly(2026, 11, 28), CarStatus.Closed, SeedUsers.Dev.Id),
            Make(5, "Supplier batch certificate missing for alloy plate", "Delivery arrived without the batch certificate.", "Critical", 2, new DateOnly(2026, 12, 10), CarStatus.Verification, SeedUsers.Ravi.Id),
            Make(6, "Torque wrench calibration overdue on line 2", "Calibration sticker shows a date three weeks in the past.", "Minor", 3, new DateOnly(2026, 12, 22), CarStatus.Open, null),
            Make(7, "Seal failure found on booster ring during inspection", "Seal cracked during routine inspection of the booster ring.", "Major", 4, new DateOnly(2026, 12, 18), CarStatus.RootCauseAnalysis, SeedUsers.Dev.Id));
    }

    private static CarRequest Make(int number, string title, string description, string severity, int dayOffset, DateOnly due, CarStatus status, string? ownerId)
    {
        return new CarRequest
        {
            Id = new Guid(number, 0, 0, [0, 0, 0, 0, 0, 0, 0, 1]),
            Number = "CAR-" + number.ToString("D4", System.Globalization.CultureInfo.InvariantCulture),
            Title = title,
            Description = description,
            Severity = severity,
            DueDate = due,
            InitiatorId = SeedUsers.Asha.Id,
            CreatedAt = Start.AddDays(dayOffset),
            Status = status,
            OwnerId = ownerId,
        };
    }
}
