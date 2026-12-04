using Car.Application.Abstractions;
using Car.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Tests;

/// <summary>
/// A fresh in-memory SQLite database per test class. It builds the real CarDbContext, so it also proves the
/// Evidence module adds the Attachments table to the shared context.
/// </summary>
public sealed class SqliteFixture : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public SqliteFixture()
    {
        _connection.Open();
        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public CarDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<CarDbContext>()
            .UseSqlite(_connection)
            .ReplaceService<Microsoft.EntityFrameworkCore.Infrastructure.IModelCustomizer, Car.Evidence.Infrastructure.EvidenceModelCustomizer>()
            .Options);

    public void Dispose() => _connection.Dispose();
}

public sealed class FakeUser(string? id) : ICurrentUser
{
    public string? Id => id;

    public bool IsAuthenticated => id is not null;

    public bool IsInRole(string role) => false;
}

public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

/// <summary>The real app with its own temporary database, so HTTP tests never touch a developer's data.</summary>
public sealed class EvidenceWebFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"car-evidence-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("ConnectionStrings:Car", $"Data Source={_dbPath}");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}
