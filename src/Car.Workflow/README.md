# Car.Workflow

**Responsibility:** Move a CAR between statuses with the transition table, required fields and role checks; reassign the owner.

**Owns (data):** Status and version columns on a CAR (shared row, written only by this slice).

**Planned endpoints:** POST /cars/{id}/transitions, PUT /cars/{id}/owner

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `WorkflowModule.cs` only.
- Tests live in `tests/Car.Workflow.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
