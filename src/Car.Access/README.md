# Car.Access

**Responsibility:** Decide who the user is and which role they hold; sign-in, session and role checks.

**Owns (data):** Users, roles and the sign-in cookie (ASP.NET Core Identity tables).

**Planned endpoints:** POST /auth/login (outside /api), GET /api/v1/me

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `AccessModule.cs` only.
- Tests live in `tests/Car.Access.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
