using Car.Domain.Common;

namespace Car.Application.Raise;

/// <summary>The fields a person fills in when raising or editing a CAR, with the rules for them in one place.</summary>
public sealed record CarInput(string? Title, string? Description, string? Severity, DateOnly? DueDate)
{
    public const int MaxTitle = 200;
    public const int MaxDescription = 4000;

    public Error? Validate(DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(Title) || Title.Trim().Length > MaxTitle)
        {
            return Error.Validation("raise.title", $"Enter a title of up to {MaxTitle} characters.");
        }

        if (string.IsNullOrWhiteSpace(Description) || Description.Trim().Length > MaxDescription)
        {
            return Error.Validation("raise.description", $"Describe the problem in up to {MaxDescription} characters.");
        }

        if (Severity is null || !RaiseErrors.Severities.Contains(Severity))
        {
            return Error.Validation("raise.severity", "Choose Minor, Major or Critical.");
        }

        if (DueDate is { } due && due < today)
        {
            return Error.Validation("raise.due_date", "The due date cannot be in the past.");
        }

        return null;
    }
}
