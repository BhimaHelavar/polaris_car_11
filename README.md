# CAR in a Day: Polaris-Car-11

Corrective Action Request app for Acme Rockets. Local-only MVP: ASP.NET Core (.NET 10) with Clean Architecture, an Angular 20 client served from the same origin, SQLite, local files.

## Run it
Prerequisites: .NET 10 SDK, Node 22, PowerShell, SQL Server LocalDB (installed with Visual Studio; check with `sqllocaldb info`).

```powershell
./scripts/run.ps1            # API on https://localhost:5001
cd client; npm ci; npm start # Angular dev server on http://localhost:4200 (proxies /api)
./scripts/check.ps1          # every check CI runs; run before each push
./scripts/slice-test.ps1 Raise   # fast: only your slice's tests + architecture rules
```

## Architecture (see docs/decisions/0004-clean-architecture.md)
```
Car.Web  ->  Car.Infrastructure  ->  Car.Application  ->  Car.Domain
```
- **Domain**: entities and business rules. No packages.
- **Application**: use cases and the interfaces they need (`IAppDbContext`, `ICurrentUser`, `IActivityRecorder`).
- **Infrastructure**: EF Core/SQLite, files, notification log.
- **Web**: HTTP endpoints, sign-in, health, and the Angular host.

## Team ownership: one slice each, in every layer
| Slice | Folders (inside each layer) | Client | Owns |
|---|---|---|---|
| Access | `.../Access` | `features/access` | sign-in, session, roles, `/api/v1/me` |
| Raise | `.../Raise` | `features/raise` | create, edit, list, show CARs, CAR numbers |
| Workflow | `.../Workflow` | `features/workflow` | transitions, owner assignment |
| Evidence | `.../Evidence` | `features/evidence` | attachments |
| Activity | `.../Activity` | `features/activity` | history, notifications |

"Inside each layer" means `src/Car.Domain/<Slice>`, `src/Car.Application/<Slice>`, `src/Car.Infrastructure/<Slice>` and `src/Car.Web/Endpoints/<Slice>`. Reference example: `Activity` (entity, `GetCarHistory` use case, `ActivityRecorder`, endpoint, test).

## Adding a use case (the same five steps for every slice)
1. **Domain**: entity or rule in `Car.Domain/<Slice>` (pure code, unit test it).
2. **Application**: command/query record + handler implementing `ICommandHandler<,>` in `Car.Application/<Slice>`. It is registered automatically with logging.
3. **Infrastructure**: an `IEntityTypeConfiguration<T>` inside your own `Car.Infrastructure/<Slice>` folder if you add a table, and register services in your `<Slice>Module` (found automatically).
4. **Web**: add a route in `Car.Web/Endpoints/<Slice>/<Slice>Endpoints.cs`. It sits inside the authenticated group.
5. **Client**: a page under `client/src/app/features/<slice>`.

## Database (SQL Server LocalDB)
The app uses the connection string `ConnectionStrings:Car` in `src/Car.Web/appsettings.json` (default: LocalDB, database `CarDb`). On start the app creates the database, every table and the seed data if missing (always in Development; in any environment while `Database:SeedOnStart` is true in `appsettings.json`). The log lines `Database CarDb is ready.` and `Seed data is in place.` confirm it. In SSMS connect to `(localdb)\MSSQLLocalDB`, press refresh and open `CarDb`. To use another server, set the connection string with user-secrets or the `ConnectionStrings__Car` environment variable. After a model change, drop the database (`DROP DATABASE CarDb` in SSMS) and start the app again. Automated tests use in-memory SQLite (`Database:Provider` = `Sqlite`).

## Seed data (Development only)
On startup in Development, every table is filled with synthetic data (safe to run again; drop the `CarDb` database after model changes). Each slice has its own seeder: `Access` 4 users, `Raise` 5 CARs plus the number counter, `Evidence` 3 attachment rows (no real files), `Activity` history and notifications that match the CARs.

| User | Role | Password (dev only) |
|---|---|---|
| asha | Initiator | `demo-password` |
| dev, ravi | Owner | `demo-password` |
| meera | Approver | `demo-password` |

To seed more, add a class implementing `IDataSeeder` in your own slice folder; it is found automatically.

## Staying out of each other's way (see docs/decisions/0005-slice-contracts.md)
- **The CAR** (`CarRequest`, `CarStatus`) is in `Car.Domain/Common`: Raise edits the description fields, Workflow edits status and owner. Other slices use its `Id` only.
- **Your services** go in your `<Slice>Module` (Infrastructure). **Your tables** go in your own folder. Nobody edits `DependencyInjection.cs` or `CarDbContext.cs`.
- **Cross-slice needs** use ports: `IUserDirectory` (Access implements), `IActivityRecorder.Record` and `.Notify` (Activity implements).
- **Screens join** through three panel components with the same inputs (`carId`, `version`): `app-workflow-panel`, `app-evidence-panel`, `app-history-panel`. Raise's CAR detail page places them.

## What is already in place
Result pattern (`Result<T>`/`Error` to ProblemDetails 400/403/404/409), decorator (logging), dependency inversion (ports in Application), automatic registration, fallback-deny authorization and cookie auth returning 401/403, security headers, health checks, architecture tests, endpoint security test, and in the client: lazy route per slice, auth service, error interceptor and shared UI components.

More: [CONTRIBUTING.md](CONTRIBUTING.md) and [docs/decisions](docs/decisions).
