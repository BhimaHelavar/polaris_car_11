using Car.Domain.Common;

namespace Car.Infrastructure.Tests.Raise;

public class CarTableTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    [Fact]
    public async Task A_car_is_saved_and_read_back_with_its_status_and_owner()
    {
        var id = Guid.NewGuid();

        await using (var write = database.CreateContext())
        {
            write.Set<CarRequest>().Add(new CarRequest
            {
                Id = id,
                Number = "CAR-0001",
                Title = "Seal failure",
                Description = "Found during inspection",
                Severity = "Major",
                InitiatorId = "asha",
                CreatedAt = new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero),
                Status = CarStatus.Containment,
                OwnerId = "dev",
            });
            await write.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        var car = await read.Set<CarRequest>().FindAsync(id);

        Assert.NotNull(car);
        Assert.Equal(CarStatus.Containment, car.Status);
        Assert.Equal("dev", car.OwnerId);
    }
}
