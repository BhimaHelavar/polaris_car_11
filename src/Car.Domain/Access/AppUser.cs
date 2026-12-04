using Car.Domain.Common;
using Car.Domain.Security;

namespace Car.Domain.Access;

/// <summary>A person who can sign in. Holds the lockout rules so they are testable without a database.</summary>
public sealed class AppUser
{
    public const int MaxFailedAttempts = 5;

    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private AppUser()
    {
    }

    public string Id { get; private set; } = string.Empty;

    /// <summary>Stored lower case, so sign-in is case-insensitive.</summary>
    public string UserName { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    /// <summary>One of <see cref="Roles"/>, or empty for a signed-in user with no role.</summary>
    public string Role { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public int FailedAttempts { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static AppUser Create(string userName, string displayName, string role, string passwordHash, string? id = null)
    {
        Guard.NotNullOrWhiteSpace(userName, nameof(userName));
        Guard.NotNullOrWhiteSpace(displayName, nameof(displayName));
        Guard.NotNullOrWhiteSpace(passwordHash, nameof(passwordHash));

        if (role.Length > 0 && !Roles.Satisfies([role], role))
        {
            throw new ArgumentException($"Unknown role '{role}'.", nameof(role));
        }

        return new AppUser
        {
            Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id,
            UserName = userName.Trim().ToLowerInvariant(),
            DisplayName = displayName.Trim(),
            Role = role,
            PasswordHash = passwordHash,
        };
    }

    public bool IsLocked(DateTimeOffset now) => LockedUntil is { } until && until > now;

    /// <summary>Counts a wrong password. The fifth in a row locks the account for 15 minutes.</summary>
    public void RegisterFailure(DateTimeOffset now)
    {
        FailedAttempts++;
        if (FailedAttempts >= MaxFailedAttempts)
        {
            LockedUntil = now.Add(LockoutDuration);
            FailedAttempts = 0;
        }
    }

    public void RegisterSuccess()
    {
        FailedAttempts = 0;
        LockedUntil = null;
    }
}
