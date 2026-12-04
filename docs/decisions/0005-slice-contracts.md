# 0005 How five slices work without touching each other
Status: accepted

**Context.** `SliceIsolationTests` forbids a slice from using another slice's types, yet Raise and Workflow both change the same CAR, and every slice needs history, notifications and users.

**Decision.**
| Need | Where it lives | Who changes it |
|---|---|---|
| The CAR and its stages | `Car.Domain/Common/CarRequest.cs`, `CarStatus.cs` | tech lead (shape); Raise writes description fields, Workflow writes `Status` and `OwnerId` |
| "Does this user exist?" | port `IUserDirectory` (Application/Abstractions), implemented in `Car.Infrastructure/Access` | Access |
| History and notifications | port `IActivityRecorder` (`Record`, `Notify`), implemented in `Car.Infrastructure/Activity` | Activity |
| Service registration | one `<Slice>Module : IInfrastructureModule` per slice, discovered automatically | each owner, own module only |
| Tables | `IEntityTypeConfiguration<T>` in the owning slice's Infrastructure folder | each owner |
| Screens | panel components `app-workflow-panel`, `app-evidence-panel`, `app-history-panel`, each with inputs `carId` and `version` and output `changed`; Raise's CAR detail page hosts them | each owner builds their panel |

**Rules.** Handlers call `SaveChangesAsync` once, after `Record` and `Notify`, so data, history and notifications commit together. Workflow commands carry the expected status and return `Conflict` if it changed. Edit a shared file only through the tech lead.

**Consequences.** Each owner's work is in their own folders in every layer, so merges rarely collide. Until Access ships, `IUserDirectory` has no implementation registered; slices that need it use a fake in tests.
