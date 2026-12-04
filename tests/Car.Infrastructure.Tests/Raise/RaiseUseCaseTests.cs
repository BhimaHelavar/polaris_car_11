using Car.Application.Abstractions;
using Car.Application.Raise;
using Car.Domain.Activity;
using Car.Domain.Common;
using Car.Infrastructure.Activity;

namespace Car.Infrastructure.Tests.Raise;

public class RaiseUseCaseTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);
    private static readonly CarInput Valid = new("Seal failure", "Cracked during inspection", "Major", new DateOnly(2026, 12, 20));

    [Fact]
    public async Task Raising_cars_hands_out_consecutive_numbers_and_records_history()
    {
        var first = await Create("asha", Valid);
        var second = await Create("asha", Valid with { Title = "Second" });

        Assert.Matches(@"^CAR-\d{4}$", first.Number);
        Assert.Equal(int.Parse(first.Number[4..]) + 1, int.Parse(second.Number[4..]));

        await using var read = database.CreateContext();
        var car = await read.Set<CarRequest>().FindAsync(first.Id);
        Assert.Equal(CarStatus.Open, car!.Status);
        Assert.Equal("asha", car.InitiatorId);
        Assert.Single(read.Set<CarHistoryEntry>().Where(h => h.CarId == first.Id && h.Action == "Created"));
    }

    [Theory]
    [InlineData("", "d", "Major")]
    [InlineData("t", "", "Major")]
    [InlineData("t", "d", "Huge")]
    public async Task Invalid_input_is_refused_with_a_validation_error(string title, string description, string severity)
    {
        await using var context = database.CreateContext();
        var handler = new CreateCarHandler(context, new FakeUser("asha"), Recorder(context), new FixedClock(Now));

        var result = await handler.HandleAsync(new CreateCarCommand(new CarInput(title, description, severity, null)), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task A_due_date_in_the_past_is_refused()
    {
        await using var context = database.CreateContext();
        var handler = new CreateCarHandler(context, new FakeUser("asha"), Recorder(context), new FixedClock(Now));

        var result = await handler.HandleAsync(new CreateCarCommand(Valid with { DueDate = new DateOnly(2026, 1, 1) }), CancellationToken.None);

        Assert.Equal("raise.due_date", result.Error!.Code);
    }

    [Fact]
    public async Task The_list_filters_by_status_and_search_text()
    {
        var created = await Create("asha", Valid with { Title = "Gasket leak on pump" });

        await using var context = database.CreateContext();
        var handler = new ListCarsHandler(context, new FakeUser("asha"));

        var byText = await handler.HandleAsync(new ListCarsQuery(null, "Gasket", false), CancellationToken.None);
        var wrongStatus = await handler.HandleAsync(new ListCarsQuery("Closed", "Gasket", false), CancellationToken.None);
        var other = await new ListCarsHandler(context, new FakeUser("someone")).HandleAsync(new ListCarsQuery(null, "Gasket", true), CancellationToken.None);

        Assert.Contains(byText.Value, c => c.Id == created.Id);
        Assert.Empty(wrongStatus.Value);
        Assert.Empty(other.Value);
    }

    [Fact]
    public async Task Only_the_initiator_can_edit_and_each_change_is_recorded()
    {
        var created = await Create("asha", Valid);

        await using var context = database.CreateContext();
        var stranger = await new UpdateCarHandler(context, new FakeUser("dev"), Recorder(context), new FixedClock(Now))
            .HandleAsync(new UpdateCarCommand(created.Id, Valid), CancellationToken.None);
        Assert.Equal(ErrorType.Forbidden, stranger.Error!.Type);

        var edited = await new UpdateCarHandler(context, new FakeUser("asha"), Recorder(context), new FixedClock(Now))
            .HandleAsync(new UpdateCarCommand(created.Id, Valid with { Severity = "Critical" }), CancellationToken.None);
        Assert.True(edited.IsSuccess);

        await using var read = database.CreateContext();
        Assert.Equal("Critical", (await read.Set<CarRequest>().FindAsync(created.Id))!.Severity);
        Assert.Single(read.Set<CarHistoryEntry>().Where(h => h.CarId == created.Id && h.Field == "Severity"));
    }

    [Fact]
    public async Task A_closed_car_cannot_be_edited_and_a_missing_car_is_not_found()
    {
        var id = Guid.NewGuid();
        await using (var write = database.CreateContext())
        {
            write.Set<CarRequest>().Add(new CarRequest
            {
                Id = id,
                Number = "CAR-0900",
                Title = "t",
                Description = "d",
                Severity = "Minor",
                InitiatorId = "asha",
                CreatedAt = Now,
                Status = CarStatus.Closed,
            });
            await write.SaveChangesAsync();
        }

        await using var context = database.CreateContext();
        var handler = new UpdateCarHandler(context, new FakeUser("asha"), Recorder(context), new FixedClock(Now));

        Assert.Equal("raise.locked", (await handler.HandleAsync(new UpdateCarCommand(id, Valid), CancellationToken.None)).Error!.Code);
        Assert.Equal(ErrorType.NotFound, (await handler.HandleAsync(new UpdateCarCommand(Guid.NewGuid(), Valid), CancellationToken.None)).Error!.Type);
    }

    private async Task<CreatedCar> Create(string userId, CarInput input)
    {
        await using var context = database.CreateContext();
        var handler = new CreateCarHandler(context, new FakeUser(userId), Recorder(context), new FixedClock(Now));
        var result = await handler.HandleAsync(new CreateCarCommand(input), CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private static IActivityRecorder Recorder(Car.Infrastructure.Persistence.CarDbContext context) =>
        new ActivityRecorder(context, new FakeUser("asha"), new FixedClock(Now));
}
