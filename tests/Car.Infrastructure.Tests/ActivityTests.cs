using Car.Application.Abstractions;
using Car.Application.Activity;
using Car.Infrastructure.Activity;

namespace Car.Infrastructure.Tests;

public class ActivityTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    [Fact]
    public async Task Recorded_history_is_saved_with_the_user_and_the_clock_and_read_back_in_order()
    {
        var carId = Guid.NewGuid();
        var otherCar = Guid.NewGuid();
        var now = new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

        await using (var write = database.CreateContext())
        {
            var recorder = new ActivityRecorder(write, new FakeUser("asha"), new FixedClock(now));
            recorder.Record(new ActivityEntry(carId, "Created"));
            recorder.Record(new ActivityEntry(carId, "FieldChanged", "Title", "Old", "New"));
            recorder.Record(new ActivityEntry(otherCar, "Created"));
            await write.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        var result = await new GetCarHistoryHandler(read).HandleAsync(new GetCarHistoryQuery(carId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Count);
        Assert.All(result.Value, item => Assert.Equal("asha", item.UserId));
        Assert.All(result.Value, item => Assert.Equal(now, item.At));
    }

    [Fact]
    public async Task Unknown_car_has_an_empty_history()
    {
        await using var read = database.CreateContext();

        var result = await new GetCarHistoryHandler(read).HandleAsync(new GetCarHistoryQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.Empty(result.Value);
    }
}
