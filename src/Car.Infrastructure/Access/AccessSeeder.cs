using Car.Application.Abstractions;
using Car.Domain.Access;
using Car.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Access;

/// <summary>Four synthetic users: an initiator, two owners and an approver.</summary>
public sealed class AccessSeeder : IDataSeeder
{
    public int Order => 10;

    public async Task SeedAsync(IAppDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Set<AppUser>().AnyAsync(cancellationToken))
        {
            return;
        }

        foreach (var user in SeedUsers.All)
        {
            db.Set<AppUser>().Add(AppUser.Create(user.UserName, user.DisplayName, user.Role, PasswordHasher.Hash(SeedUsers.DemoPassword), user.Id));
        }
    }
}
