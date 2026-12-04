namespace Car.SharedKernel.Messaging;

/// <summary>One thing that happened to a CAR, for the history timeline.</summary>
public sealed record ActivityEntry(
    Guid CarId,
    string Action,
    string? Field = null,
    string? OldValue = null,
    string? NewValue = null,
    string? Comment = null);

/// <summary>
/// The only way a slice tells the Activity slice that something happened.
/// It adds to the current unit of work and never saves, so history is written
/// in the same transaction as the change itself.
/// </summary>
public interface IActivityRecorder
{
    void Record(ActivityEntry entry);
}
