# Car.Workflow

**Responsibility:** Move a CAR between statuses with the transition table, required fields and role checks; reassign the owner.

**Assigned owner:** Abhinav

**Owns (data):** Status and version columns on a CAR (shared row, written only by this slice).

**Planned screens:** Workflow panel (stepper, owner picker, Move on and Cancel buttons); My queue page at `/workflow`

**Planned endpoints:** POST /cars/{id}/transitions, POST /cars/{id}/owner, GET /cars/{id}/transitions, GET /workflow/queue

## Delivery flow for Abhinav

Use the product requirements and architecture guidance as the source of truth. Keep all business rules in this slice's pure domain code, then let the application, web and client layers read from that single workflow model.

### 1. Domain flow
- Build one pure transition table in `Domain/` for these statuses only: `Draft`, `Open`, `Containment`, `RootCauseAnalysis`, `CorrectiveAction`, `Verification`, `Closed`, `Cancelled`.
- Allow only the documented transitions:
  - `Draft -> Open` by the initiator
  - `Open -> Containment` by the assigned owner
  - `Containment -> RootCauseAnalysis` by the assigned owner
  - `RootCauseAnalysis -> CorrectiveAction` by the assigned owner
  - `CorrectiveAction -> Verification` by the assigned owner
  - `Verification -> Closed` by the approver
  - `Verification -> CorrectiveAction` by the approver when rejected
  - `Any non-final status -> Cancelled` by the approver
- Enforce required fields before each move, and reject every transition that is not in the table.
- Enforce role rules in the domain model: the owner cannot close; only the approver closes or cancels.
- The transition command must carry the expected current status and return `Conflict` if the CAR already moved.

### 2. Application flow
- Add one command handler per use case in `Features/`:
  - move a CAR to the next or requested status
  - cancel a CAR with a required comment
  - reject a CAR back to corrective action
  - assign or reassign the owner
  - query which actions the current user may take
  - query the current user's workflow queue
- Read the current user through `ICurrentUser`; never accept actor identity from the request body.
- Keep the slice boundary intact: talk to other behavior through `Car.SharedKernel` abstractions only.

### 3. Persistence and side effects flow
- This slice does not own a table of its own; it updates `Status`, `OwnerId` and the concurrency/version data on `Cars`.
- For every owner change or workflow change:
  - call `IActivityRecorder.Record(...)`
  - trigger notification work for the affected users
  - call `SaveChangesAsync` once
- Owner assignment must notify the new owner.
- Double-clicking Move on must not create two moves: use the expected-status/concurrency guard on the server, and disable or debounce the client action while the request is in flight.

### 4. Web/API flow
- Keep endpoints thin inside `WorkflowModule.cs`; map request DTOs, call a handler and return the shared HTTP result shape.
- Expose:
  - `POST /cars/{id}/transitions`
  - `POST /cars/{id}/owner`
  - `GET /cars/{id}/transitions`
  - `GET /workflow/queue`
- Return `409 Conflict` when the expected status no longer matches.
- Return business-rule failures for illegal moves, missing required fields and wrong-role actions.

### 5. Client flow
- Build the workflow UI under `client/src/app/features/workflow`.
- Workflow panel responsibilities:
  - show the current status as a stepper
  - load allowed actions from `GET /cars/{id}/transitions`
  - show the owner picker for approvers
  - submit Move on and Cancel actions
- My queue page responsibilities:
  - show work items returned from `GET /workflow/queue`
  - focus on CARs the current user can act on now
- Prevent duplicate submits in the UI so Move on is single-shot per click burst.

### 6. Tests that must exist
- Contract tests proving every allowed move works.
- Negative tests proving every other move returns an error.
- Role tests in the `FR10_Owner_cannot_close` style for each rule.
- Assignment tests proving the owner is notified when assigned.
- Concurrency/idempotency tests proving a double click on Move on results in one move, not two.

### 7. Files Abhinav owns in this slice
- `src/Car.Workflow/Domain`
- `src/Car.Workflow/Features`
- `src/Car.Workflow/WorkflowModule.cs`
- `tests/Car.Workflow.Tests`
- `client/src/app/features/workflow`

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `WorkflowModule.cs` only.
- Tests live in `tests/Car.Workflow.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
