# Car.Evidence

**Responsibility:** Store, validate, serve and soft-delete files attached to a CAR.

**Owns (data):** Attachment rows and the private file folder.

**Planned endpoints:** POST /cars/{id}/attachments, GET /cars/{id}/attachments/{aid}, DELETE /cars/{id}/attachments/{aid}

## Rules for this slice
- Reference only `Car.SharedKernel`. Never reference another slice (an architecture test fails the build if you do).
- Talk to other slices only through SharedKernel interfaces such as `ICurrentUser` and `IActivityRecorder`.
- One use case = one `ICommandHandler`. Endpoints stay thin and call a handler.
- Put pure business rules in `Domain/` with no EF Core or ASP.NET types, so their tests run in milliseconds.
- Register services and endpoints in `EvidenceModule.cs` only.
- Tests live in `tests/Car.Evidence.Tests` and are named after the requirement, for example `FR10_Owner_cannot_close`.
