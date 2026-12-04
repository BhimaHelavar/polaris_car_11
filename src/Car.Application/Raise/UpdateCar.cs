using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace Car.Application.Raise;

public sealed record UpdateCarCommand(Guid Id, CarInput Input);

public sealed record UpdatedCar(Guid Id);

/// <summary>Edits the descriptive fields. Status and owner belong to Workflow and are never touched here.</summary>
public sealed class UpdateCarHandler(IAppDbContext db, ICurrentUser user, IActivityRecorder activity, TimeProvider clock)
    : ICommandHandler<UpdateCarCommand, UpdatedCar>
{
    public async Task<Result<UpdatedCar>> HandleAsync(UpdateCarCommand command, CancellationToken cancellationToken)
    {
        var car = await db.Set<CarRequest>().FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);
        if (car is null)
        {
            return Result.Failure<UpdatedCar>(RaiseErrors.NotFound());
        }

        if (user.Id != car.InitiatorId && !user.IsInRole(Roles.Approver))
        {
            return Result.Failure<UpdatedCar>(RaiseErrors.NotAllowed());
        }

        if (car.Status is CarStatus.Closed or CarStatus.Cancelled)
        {
            return Result.Failure<UpdatedCar>(RaiseErrors.Locked());
        }

        var input = command.Input;
        var invalid = input.Validate(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime));
        if (invalid is not null)
        {
            return Result.Failure<UpdatedCar>(invalid);
        }

        Change(car.Id, "Title", car.Title, input.Title!.Trim(), v => car.Title = v);
        Change(car.Id, "Description", car.Description, input.Description!.Trim(), v => car.Description = v);
        Change(car.Id, "Severity", car.Severity, input.Severity!, v => car.Severity = v);

        if (car.DueDate != input.DueDate)
        {
            activity.Record(new ActivityEntry(car.Id, "Updated", "DueDate", car.DueDate?.ToString("yyyy-MM-dd"), input.DueDate?.ToString("yyyy-MM-dd")));
            car.DueDate = input.DueDate;
        }

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(new UpdatedCar(car.Id));

        void Change(Guid id, string field, string oldValue, string newValue, Action<string> apply)
        {
            if (oldValue == newValue)
            {
                return;
            }

            activity.Record(new ActivityEntry(id, "Updated", field, oldValue, newValue));
            apply(newValue);
        }
    }
}
