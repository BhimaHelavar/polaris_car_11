# Car.Activity

**Responsibility:** Record what happened to a CAR (history) and who to tell (notifications); show the timeline.

**Owns (data):** History rows, notification rows and the notifications log file.

**Planned endpoints:** GET /cars/{id}/history

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `ActivityModule.cs` only.
- Tests live in `tests/Car.Activity.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
