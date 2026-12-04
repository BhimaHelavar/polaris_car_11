namespace Car.Application.Abstractions;

/// <summary>A person, as other slices need to see them.</summary>
public sealed record UserRef(string Id, string DisplayName, string Role);

/// <summary>
/// Lets any slice check that a user exists (for example Workflow when it assigns an owner).
/// Implemented by the Access slice in Infrastructure.
/// </summary>
public interface IUserDirectory
{
    Task<UserRef?> FindAsync(string userId, CancellationToken cancellationToken);
}
