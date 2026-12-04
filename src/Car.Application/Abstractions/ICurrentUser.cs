namespace Car.Application.Abstractions;

/// <summary>
/// The signed-in user. Always read from the session, never from a request body.
/// Implemented in the Web layer.
/// </summary>
public interface ICurrentUser
{
    string? Id { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}
