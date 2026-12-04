using Car.Domain.Common;

namespace Car.Application.Raise;

public static class RaiseErrors
{
    public static readonly string[] Severities = ["Minor", "Major", "Critical"];

    public static Error NotFound() => Error.NotFound("raise.not_found", "That CAR does not exist.");

    public static Error Locked() =>
        Error.Conflict("raise.locked", "A closed or cancelled CAR can no longer be edited.");

    public static Error NotAllowed() =>
        Error.Forbidden("raise.not_allowed", "Only the person who raised the CAR, or an approver, can edit it.");
}
