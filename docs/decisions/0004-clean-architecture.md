# 0004 Clean Architecture, one set of layers, a folder per slice
Status: accepted

**Context.** The team wants Clean Architecture, and five owners must still work independently.

**Decision.** Four projects, dependencies point inward:

```
Car.Web  ->  Car.Infrastructure  ->  Car.Application  ->  Car.Domain
   \_____________________________________/
   (Web is the composition root and also references Application)
```

| Layer | Holds | May reference |
|---|---|---|
| `Car.Domain` | entities, business rules, `Result`/`Error`, `Roles` | nothing |
| `Car.Application` | use cases (`ICommandHandler`), ports (`IAppDbContext`, `ICurrentUser`, `IActivityRecorder`) | Domain |
| `Car.Infrastructure` | EF Core + SQLite, entity mappings, `ActivityRecorder`, files, notification log | Application |
| `Car.Web` | minimal API endpoints, auth, health, Angular host, `ICurrentUser` implementation | all |

Inside every layer there is one folder per slice (`Access`, `Raise`, `Workflow`, `Evidence`, `Activity`). A slice owner works in their folder in each layer and in `client/.../features/<slice>`.

**Automatic wiring (so owners never edit shared files):**
- Use cases: any class implementing `ICommandHandler<,>` in Application is registered with the logging decorator.
- Endpoints: any class implementing `IEndpointGroup` in Web is mapped on the authenticated `/api/v1` group.
- Tables: any `IEntityTypeConfiguration<T>` in Infrastructure is applied to `CarDbContext`.

**Enforced by tests:** `DependencyRuleTests` (layer direction, Domain is pure, Application has no web stack) and `SliceIsolationTests` (a slice namespace never uses another slice's types).

**Consequences.** Business rules are testable without EF or HTTP. Merge conflicts stay small because slice folders do not overlap. Shared files (`Common`, `Abstractions`, `Messaging`, `CarDbContext`, `Program.cs`) are tech-lead owned.
