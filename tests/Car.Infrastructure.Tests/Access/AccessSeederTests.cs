using Car.Domain.Access;
using Car.Infrastructure.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Car.Infrastructure.Tests.Access;

public sealed class AccessSeederTests : IDisposable
{
    private readonly SqliteFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private async Task SeedAsync(string? password)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Access:SeedPassword"] = password })
            .Build();
        await using var db = _fixture.CreateContext();
        await new AccessSeeder(db, new Pbkdf2PasswordHasher(1000), config, NullLogger<AccessSeeder>.Instance)
            .SeedAsync(CancellationToken.None);
    }

    [Fact]
    public async Task Creates_four_demo_users_and_is_safe_to_run_twice()
    {
        await SeedAsync("demo-password");
        await SeedAsync("demo-password");

        await using var db = _fixture.CreateContext();
        Assert.Equal(4, await db.Set<AppUser>().CountAsync());
    }

    [Fact]
    public async Task Creates_nobody_when_no_password_is_configured()
    {
        await SeedAsync(null);

        await using var db = _fixture.CreateContext();
        Assert.Equal(0, await db.Set<AppUser>().CountAsync());
    }
}
