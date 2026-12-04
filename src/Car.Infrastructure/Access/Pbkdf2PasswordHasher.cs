using System.Security.Cryptography;
using Car.Application.Abstractions;

namespace Car.Infrastructure.Access;

/// <summary>
/// PBKDF2 with HMAC-SHA256 and a random salt per password, using only the .NET base library.
/// Stored as <c>v1.{iterations}.{salt}.{hash}</c>, so the cost can be raised later without breaking old hashes.
/// </summary>
public sealed class Pbkdf2PasswordHasher(int iterations) : IPasswordHasher
{
    public const int DefaultIterations = 600_000;

    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const string Version = "v1";

    private string? _dummyHash;

    public string DummyHash => _dummyHash ??= Hash(Guid.NewGuid().ToString("N"));

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Version}.{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hash)
    {
        var parts = hash.Split('.');
        if (parts.Length != 4 || parts[0] != Version || !int.TryParse(parts[1], out var cost) || cost < 1)
        {
            return false;
        }

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, cost, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
