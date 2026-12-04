using Car.Application.Abstractions;

namespace Car.Infrastructure.Access;

/// <summary>Gives the Application layer its <see cref="IPasswordHasher"/> port, backed by <see cref="PasswordHasher"/>.</summary>
public sealed class PasswordHasherAdapter : IPasswordHasher
{
    private readonly Lazy<string> _dummyHash = new(() => PasswordHasher.Hash(Guid.NewGuid().ToString("N")));

    public string DummyHash => _dummyHash.Value;

    public string Hash(string password) => PasswordHasher.Hash(password);

    public bool Verify(string password, string hash) => PasswordHasher.Verify(password, hash);
}
