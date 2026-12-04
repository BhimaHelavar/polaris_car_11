using Car.Application.Abstractions;
using Car.Domain.Access;
using Car.Domain.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Car.Infrastructure.Access;

/// <summary>
/// Creates four synthetic demo users (never real people). The password comes from configuration
/// (<c>Access:SeedPassword</c>), never from code, and nothing is created when it is empty.
/// </summary>
public sealed class AccessSeeder(
    IAppDbContext db,
    IPasswordHasher hasher,
    IConfiguration configuration,
    ILogger<AccessSeeder> logger)
    : IDataSeeder
{
    private static readonly (string UserName, string DisplayName, string Role)[] DemoUsers =
    [
        ("asha.initiator", "Asha Rao", Roles.Initiator),
        ("omar.owner", "Omar Khan", Roles.Owner),
        ("priya.approver", "Priya Nair", Roles.Approver),
        ("noel.norole", "Noel Das", string.Empty),
    ];

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var password = configuration["Access:SeedPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Access:SeedPassword is not set, so no demo users were created.");
            return;
        }

        var existing = await db.Set<AppUser>().Select(u => u.UserName).ToListAsync(cancellationToken);

        foreach (var (userName, displayName, role) in DemoUsers.Where(d => !existing.Contains(d.UserName)))
        {
            db.Set<AppUser>().Add(AppUser.Create(userName, displayName, role, hasher.Hash(password)));
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
