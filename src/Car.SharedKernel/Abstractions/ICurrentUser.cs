namespace Car.SharedKernel.Abstractions;

/// <summary>
/// The signed-in user. Always read from the session, never from a request body.
/// Slices depend on this interface only (dependency inversion).
/// </summary>
public interface ICurrentUser
{
    string? Id { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}
