namespace Car.Domain.Activity;

/// <summary>A message for one user about one CAR. The MVP stores it and writes it to a log; real delivery is an improvement point.</summary>
public sealed class Notification
{
    public Guid Id { get; init; }

    public string UserId { get; init; } = string.Empty;

    public Guid CarId { get; init; }

    public string Message { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public bool IsRead { get; set; }
}
