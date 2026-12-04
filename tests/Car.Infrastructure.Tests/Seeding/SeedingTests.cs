using Car.Domain.Access;
using Car.Domain.Activity;
using Car.Domain.Common;
using Car.Domain.Evidence;
using Car.Domain.Raise;
using Car.Infrastructure.Access;
using Car.Infrastructure.Activity;
using Car.Infrastructure.Evidence;
using Car.Infrastructure.Raise;
using Car.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Tests.Seeding;

public class SeedingTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    [Fact]
    public async Task Seeding_fills_every_table_once_and_running_it_twice_adds_nothing()
    {
        IDataSeeder[] seeders = [new ActivitySeeder(), new EvidenceSeeder(), new RaiseSeeder(), new AccessSeeder()];

        for (var run = 0; run < 2; run++)
        {
            await using var db = database.CreateContext();
            foreach (var seeder in seeders.OrderBy(s => s.Order))
            {
                await seeder.SeedAsync(db, CancellationToken.None);
                await db.SaveChangesAsync();
            }
        }

        await using var read = database.CreateContext();
        Assert.Equal(4, await read.Set<AppUser>().CountAsync());
        Assert.Equal(5, await read.Set<CarRequest>().CountAsync());
        Assert.Equal(7, (await read.Set<CarNumberCounter>().SingleAsync()).LastNumber);
        Assert.Equal(3, await read.Set<Attachment>().CountAsync());
        Assert.True(await read.Set<CarHistoryEntry>().CountAsync() >= 5);
        Assert.True(await read.Set<Notification>().CountAsync() >= 5);
    }

    [Fact]
    public void A_seeded_password_hash_verifies_only_the_right_password()
    {
        var hash = PasswordHasher.Hash(SeedUsers.DemoPassword);

        Assert.True(PasswordHasher.Verify(SeedUsers.DemoPassword, hash));
        Assert.False(PasswordHasher.Verify("wrong", hash));
        Assert.NotEqual(hash, PasswordHasher.Hash(SeedUsers.DemoPassword));
    }
}
