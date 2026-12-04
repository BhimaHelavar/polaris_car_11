using Car.Domain.Activity;
using Car.Infrastructure.Activity;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Tests.Activity;

public class NotificationTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    [Fact]
    public async Task Notify_is_saved_for_the_named_user_in_the_same_unit_of_work()
    {
        var carId = Guid.NewGuid();
        var now = new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

        await using (var write = database.CreateContext())
        {
            var recorder = new ActivityRecorder(write, new FakeUser("meera"), new FixedClock(now));
            recorder.Notify("dev", carId, "You were assigned CAR-0001");
            await write.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        var rows = await read.Set<Notification>().Where(n => n.CarId == carId).ToListAsync();

        var row = Assert.Single(rows);
        Assert.Equal("dev", row.UserId);
        Assert.False(row.IsRead);
    }
}
