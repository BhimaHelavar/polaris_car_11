namespace Car.Application.Abstractions;

/// <summary>One thing that happened to a CAR, for the history timeline.</summary>
public sealed record ActivityEntry(
    Guid CarId,
    string Action,
    string? Field = null,
    string? OldValue = null,
    string? NewValue = null,
    string? Comment = null);

/// <summary>
/// How a use case records history. It adds to the current unit of work and never saves,
/// so history is written in the same transaction as the change itself.
/// </summary>
public interface IActivityRecorder
{
    void Record(ActivityEntry entry);

    /// <summary>Queues a notification for one user. Like <see cref="Record"/>, it never saves.</summary>
    void Notify(string userId, Guid carId, string message);
}
