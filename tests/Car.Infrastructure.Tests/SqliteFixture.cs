using Car.Application.Abstractions;
using Car.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Tests;

/// <summary>A fresh in-memory SQLite database per test class, closed on dispose.</summary>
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
        new(new DbContextOptionsBuilder<CarDbContext>().UseSqlite(_connection).Options);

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
