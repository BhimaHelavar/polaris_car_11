# 0001 Modular monolith with five vertical slices
Status: accepted

**Context.** Five people build in about three hours and must not block each other.
**Decision.** One deployable host. Each slice is its own project with its own tests and a single `IModule`. Slices reference only `Car.SharedKernel`. Only `Car.Web` references all of them.
**Consequences.** Independent ownership and merge-friendly diffs. An architecture test fails the build on cross-slice references. Shared state is reached through interfaces (`ICurrentUser`, `IActivityRecorder`).
