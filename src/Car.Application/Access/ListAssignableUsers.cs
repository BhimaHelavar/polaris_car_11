using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Access;
using Car.Domain.Common;
using Car.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Access;

public sealed record ListAssignableUsersQuery;

/// <summary>People a CAR can be assigned to: active users who are at least an Owner.</summary>
public sealed class ListAssignableUsersHandler(IAppDbContext db)
    : ICommandHandler<ListAssignableUsersQuery, IReadOnlyList<UserRef>>
{
    public async Task<Result<IReadOnlyList<UserRef>>> HandleAsync(
        ListAssignableUsersQuery query,
        CancellationToken cancellationToken)
    {
        var users = await db.Set<AppUser>()
            .Where(u => u.IsActive && (u.Role == Roles.Owner || u.Role == Roles.Approver))
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserRef(u.Id, u.DisplayName, u.Role))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<UserRef>>(users);
    }
}
