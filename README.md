# CAR in a Day: Polaris-Car-11

Corrective Action Request app for Acme Rockets. Local-only MVP: one ASP.NET Core (.NET 10) host, an Angular 20 client served from the same origin, SQLite, local files.

## Run it
Prerequisites: .NET 10 SDK, Node 22, PowerShell.

```powershell
./scripts/run.ps1            # API on https://localhost:5001
cd client; npm ci; npm start # Angular dev server on http://localhost:4200 (proxies /api)
./scripts/check.ps1          # every check CI runs; run before each push
```

## Team ownership: one slice each
| Slice | Back end | Client | Owns |
|---|---|---|---|
| Access | `src/Car.Access` | `client/src/app/features/access` | sign-in, session, roles, `/api/v1/me` |
| Raise | `src/Car.Raise` | `.../features/raise` | create, edit, list, show CARs, CAR numbers |
| Workflow | `src/Car.Workflow` | `.../features/workflow` | transitions, owner assignment |
| Evidence | `src/Car.Evidence` | `.../features/evidence` | attachments |
| Activity | `src/Car.Activity` | `.../features/activity` | history, notifications |

Shared code: `src/Car.SharedKernel` (small, reviewed by the tech lead) and `client/src/app/{core,shared}`.
Each slice README states its responsibility and rules. Work only inside your slice; tests in `tests/Car.<Slice>.Tests`.

## What the skeleton already gives you
- **Modules**: each slice is one `IModule`; `ModuleCatalog` is the only place that lists them.
- **Own tables without touching shared code**: add an `IModelContributor` in your slice.
- **Results, not exceptions** for business failures: `Result<T>` and `Error` map to one ProblemDetails shape (400/403/404/409).
- **Use cases**: implement `ICommandHandler<TCommand,TResponse>`; register with `AddCommandHandler` to get logging for free (decorator).
- **History in the same transaction**: inject `IActivityRecorder`, call `Record(...)`, then save once.
- **Security by default**: fallback policy needs a signed-in user, `/api/v1` group is authorized, cookie auth returns 401/403 (never redirects), security headers, only `/health*` is anonymous.
- **Guard tests**: `Car.Architecture.Tests` fails if a slice references another slice; `Car.Web.Tests` fails if any `/api` route answers without a session.
- **Client**: lazy route per slice, `AuthService`, error interceptor (401 to login, 403/409/5xx message), shared `Button`, `FormField`, `StatusBadge`, `PageHeader`, `EmptyState`, `Alert`.

## Design patterns and where they live
Module/plugin (`IModule`), Result, Decorator (`LoggingCommandHandler`), Options-style config, Dependency inversion (`ICurrentUser`, `IActivityRecorder`, `TimeProvider`), Open/closed (`IModelContributor`), Guard, Interceptor chain (client).

More: [CONTRIBUTING.md](CONTRIBUTING.md) and [docs/decisions](docs/decisions).
