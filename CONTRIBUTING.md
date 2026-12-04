# Contributing

## Rules
1. **One owner per slice** (see `.github/CODEOWNERS`). Do not edit another slice. Need a change there? Ask its owner or add an interface to `Car.SharedKernel` through the tech lead.
2. **Small PRs** (about 400 changed lines or fewer), branch from `main`, squash merge.
3. **Run `./scripts/check.ps1` before pushing.** CI runs the same checks and `main` must stay green.
4. **Tests come from the requirement**, named like `FR10_Owner_cannot_close`. Do not generate tests from your own code.
5. **Second reviewer required** for auth, workflow, audit, attachments, notifications and migrations.
6. **AI use is disclosed** in the PR template. You own what you merge.

## Coding standards (enforced by `.editorconfig` and `dotnet format`)
- File-scoped namespaces, braces always, `var` where the type is obvious, `_camelCase` private fields, `I` prefix on interfaces, nullable on.
- Endpoints are thin: map the request, call one handler, return `ToHttpResult`. Business rules live in `Domain/` as pure code.
- Business failures return `Result`; exceptions are for bugs.
- The user comes from `ICurrentUser`, never from a request body. Time comes from `TimeProvider`.
- Never log long text, attachments or secrets. No secrets in code; use user-secrets or environment variables.
- Synthetic data only.

Client: standalone components, `OnPush`, signals, `inject()`, no `any`, no `console`, status always shown as text, every control labelled. `npm run lint`, `npm run format`.

## Adding to your slice
1. Domain rule in `Domain/` plus a unit test.
2. Command + handler in `Features/`, registered in `<Slice>Module.ConfigureServices`.
3. Endpoint in `<Slice>Module.MapEndpoints` (already inside the authenticated group). Add the role policy if needed.
4. Tables through an `IModelContributor`.
5. Client page under `features/<slice>`.
