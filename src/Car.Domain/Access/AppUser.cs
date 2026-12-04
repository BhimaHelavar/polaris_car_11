namespace Car.Domain.Access;

/// <summary>A person who can sign in. Passwords are stored only as a salted hash.</summary>
public sealed class AppUser
{
    public string Id { get; init; } = string.Empty;

    public string UserName { get; init; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>One of the <c>Roles</c> constants.</summary>
    public string Role { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
