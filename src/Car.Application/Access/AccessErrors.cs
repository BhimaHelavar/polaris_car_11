using Car.Domain.Common;

namespace Car.Application.Access;

public static class AccessErrors
{
    /// <summary>Same message for an unknown user, a wrong password and an inactive user, so nobody can probe user names.</summary>
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("access.invalid_credentials", "Invalid user name or password.");

    public static readonly Error Locked =
        Error.Unauthorized("access.locked", "Too many attempts. Try again in 15 minutes.");

    public static readonly Error SessionInvalid =
        Error.Unauthorized("access.session_invalid", "Your session is no longer valid. Sign in again.");
}
