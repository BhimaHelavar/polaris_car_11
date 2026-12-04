namespace Car.Domain.Activity;

/// <summary>One row of the CAR history. Insert only: no code updates or deletes it.</summary>
public sealed class CarHistoryEntry
{
    public Guid Id { get; init; }

    public Guid CarId { get; init; }

    public DateTimeOffset At { get; init; }

    public string UserId { get; init; } = string.Empty;

    public string Action { get; init; } = string.Empty;

    public string? Field { get; init; }

    public string? OldValue { get; init; }

    public string? NewValue { get; init; }

    public string? Comment { get; init; }
}
