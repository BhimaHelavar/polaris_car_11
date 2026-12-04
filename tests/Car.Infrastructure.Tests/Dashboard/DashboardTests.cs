using Car.Application.Dashboard;
using Car.Domain.Activity;
using Car.Domain.Common;

namespace Car.Infrastructure.Tests.Dashboard;

public class DashboardTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Dashboard_counts_stages_and_lists_only_my_open_cars_oldest_due_first()
    {
        var first = Guid.NewGuid();
        await using (var write = database.CreateContext())
        {
            write.Set<CarRequest>().AddRange(
                NewCar(first, "CAR-0001", CarStatus.RootCauseAnalysis, "dev", new DateOnly(2026, 12, 1)),
                NewCar(Guid.NewGuid(), "CAR-0002", CarStatus.Verification, "dev", new DateOnly(2026, 12, 20)),
                NewCar(Guid.NewGuid(), "CAR-0003", CarStatus.Closed, "dev", new DateOnly(2026, 11, 1)),
                NewCar(Guid.NewGuid(), "CAR-0004", CarStatus.Open, "ravi", new DateOnly(2026, 11, 1)));
            write.Set<Notification>().Add(new Notification { Id = Guid.NewGuid(), UserId = "dev", CarId = first, Message = "m", CreatedAt = Now });
            write.Set<CarHistoryEntry>().Add(new CarHistoryEntry { Id = Guid.NewGuid(), CarId = first, At = Now, UserId = "dev", Action = "StatusChanged" });
            await write.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        var result = await new GetDashboardHandler(read, new FakeUser("dev"), new FixedClock(Now))
            .HandleAsync(new GetDashboardQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var summary = result.Value;
        Assert.Equal(3, summary.OpenCars);
        Assert.Equal(2, summary.MyQueue);
        Assert.Equal(2, summary.Overdue);
        Assert.Equal(1, summary.AwaitingVerification);
        Assert.Equal(1, summary.UnreadNotifications);
        Assert.Equal(8, summary.ByStatus.Count);
        Assert.Equal("CAR-0001", summary.MyCars[0].Number);
        Assert.Equal("CAR-0002", summary.MyCars[1].Number);
        Assert.True(summary.MyCars[0].IsOverdue);
        Assert.Equal("CAR-0001", Assert.Single(summary.Recent).CarNumber);
    }

    [Fact]
    public async Task Dashboard_refuses_a_request_without_a_signed_in_user()
    {
        await using var read = database.CreateContext();

        var result = await new GetDashboardHandler(read, new FakeUser(null), new FixedClock(Now))
            .HandleAsync(new GetDashboardQuery(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error!.Type);
    }

    private static CarRequest NewCar(Guid id, string number, CarStatus status, string ownerId, DateOnly due) => new()
    {
        Id = id,
        Number = number,
        Title = "Title " + number,
        Description = "d",
        Severity = "Major",
        InitiatorId = "asha",
        CreatedAt = Now,
        Status = status,
        OwnerId = ownerId,
        DueDate = due,
    };
}
