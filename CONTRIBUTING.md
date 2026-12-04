# Contributing

## Rules
1. **One owner per slice** (see `.github/CODEOWNERS`). Work in your slice's folder in each layer. Do not edit another slice. Need a shared type or port? Ask the tech lead (shared folders: `Common` including `CarRequest`, `Abstractions`, `Messaging`, `Persistence`, `IInfrastructureModule`).
2. **Small PRs** (about 400 changed lines or fewer), branch from `main`, squash merge.
3. **Run `./scripts/check.ps1` before pushing.** CI runs the same checks and `main` must stay green.
4. **Tests come from the requirement**, named like `FR10_Owner_cannot_close`. Do not generate tests from your own code.
5. **Second reviewer required** for auth, workflow, audit, attachments, notifications and migrations.
6. **AI use is disclosed** in the PR template. You own what you merge.

## Coding standards (enforced by `.editorconfig` and `dotnet format`)
- File-scoped namespaces, braces always, `var` where the type is obvious, `_camelCase` private fields, `I` prefix on interfaces, nullable on.
- Dependencies point inward: Domain has none, Application uses Domain only, Infrastructure implements Application ports, Web wires it all. Architecture tests enforce this.
- Endpoints are thin: map the request, call one handler, return `ToHttpResult`. Business rules live in `Car.Domain` as pure code.
- Business failures return `Result`; exceptions are for bugs.
- The user comes from `ICurrentUser`, never from a request body. Time comes from `TimeProvider`.
- Never log long text, attachments or secrets. No secrets in code; use user-secrets or environment variables.
- Synthetic data only.

Client: standalone components, `OnPush`, signals, `inject()`, no `any`, no `console`, status always shown as text, every control labelled. `npm run lint`, `npm run format`.

## Adding to your slice
See "Adding a use case" in the README. Tests mirror the layers: `Car.Domain.Tests`, `Car.Application.Tests`, `Car.Infrastructure.Tests`, `Car.Web.Tests`. Put your tests in a folder/namespace named after your slice, for example `Car.Application.Tests/Raise`.
