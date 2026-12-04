# Car.Raise

**Responsibility:** Create, edit, find and show CARs, and allocate the CAR number.

**Owns (data):** Cars header fields and the CAR number counter.

**Planned endpoints:** POST /cars, GET /cars, GET /cars/{id}, PUT /cars/{id}

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `RaiseModule.cs` only.
- Tests live in `tests/Car.Raise.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
