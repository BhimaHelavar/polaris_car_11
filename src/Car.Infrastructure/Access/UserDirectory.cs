using Car.Application.Abstractions;
using Car.Domain.Access;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Access;

/// <summary>Lets other slices ask "does this active user exist?" without knowing how users are stored.</summary>
public sealed class UserDirectory(IAppDbContext db) : IUserDirectory
{
    public Task<UserRef?> FindAsync(string userId, CancellationToken cancellationToken) =>
        db.Set<AppUser>()
            .Where(u => u.Id == userId && u.IsActive)
            .Select(u => new UserRef(u.Id, u.DisplayName, u.Role))
            .FirstOrDefaultAsync(cancellationToken);
}
