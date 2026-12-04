namespace Car.Application.Abstractions;

/// <summary>Port for password hashing. Implemented in Infrastructure.</summary>
public interface IPasswordHasher
{
    /// <summary>A valid hash of a random password, used to keep timing equal when the user does not exist.</summary>
    string DummyHash { get; }

    string Hash(string password);

    bool Verify(string password, string hash);
}
