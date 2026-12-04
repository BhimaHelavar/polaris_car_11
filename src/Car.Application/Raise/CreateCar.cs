using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Domain.Raise;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Raise;

public sealed record CreateCarCommand(CarInput Input);

public sealed record CreatedCar(Guid Id, string Number);

/// <summary>Raises a new CAR as Open and gives it the next number (CAR-0001, CAR-0002, ...).</summary>
public sealed class CreateCarHandler(IAppDbContext db, ICurrentUser user, IActivityRecorder activity, TimeProvider clock)
    : ICommandHandler<CreateCarCommand, CreatedCar>
{
    public async Task<Result<CreatedCar>> HandleAsync(CreateCarCommand command, CancellationToken cancellationToken)
    {
        if (user.Id is not { } me)
        {
            return Result.Failure<CreatedCar>(Error.Unauthorized("raise.not_signed_in", "Sign in to raise a CAR."));
        }

        var now = clock.GetUtcNow();
        var invalid = command.Input.Validate(DateOnly.FromDateTime(now.UtcDateTime));
        if (invalid is not null)
        {
            return Result.Failure<CreatedCar>(invalid);
        }

        var counter = await db.Set<CarNumberCounter>().FirstOrDefaultAsync(c => c.Id == 1, cancellationToken);
        if (counter is null)
        {
            counter = new CarNumberCounter { Id = 1 };
            db.Set<CarNumberCounter>().Add(counter);
        }

        counter.LastNumber++;

        var car = new CarRequest
        {
            Id = Guid.NewGuid(),
            Number = $"CAR-{counter.LastNumber:0000}",
            Title = command.Input.Title!.Trim(),
            Description = command.Input.Description!.Trim(),
            Severity = command.Input.Severity!,
            DueDate = command.Input.DueDate,
            InitiatorId = me,
            CreatedAt = now,
            Status = CarStatus.Open,
        };
        db.Set<CarRequest>().Add(car);
        activity.Record(new ActivityEntry(car.Id, "Created", NewValue: car.Number));

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(new CreatedCar(car.Id, car.Number));
    }
}
