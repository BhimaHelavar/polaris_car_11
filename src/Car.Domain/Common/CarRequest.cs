namespace Car.Domain.Common;

/// <summary>
/// The CAR itself. It lives in Common because two slices change it: Raise owns the descriptive fields
/// (title, description, severity, due date) and Workflow owns <see cref="Status"/> and <see cref="OwnerId"/>.
/// Evidence and Activity refer to it by <see cref="Id"/> only. Changes to this file need the tech lead.
/// </summary>
public sealed class CarRequest
{
    public Guid Id { get; init; }

    /// <summary>Human number such as CAR-0007. Assigned by Raise on save.</summary>
    public string Number { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public DateOnly? DueDate { get; set; }

    public string InitiatorId { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public CarStatus Status { get; set; } = CarStatus.Draft;

    public string? OwnerId { get; set; }
}
