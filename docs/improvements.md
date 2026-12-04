# Improvement points (not in the 3-hour MVP)

Each item is intentionally left out of the local-only MVP. Where it would plug in is noted, so the work stays inside one layer.

| # | Improvement | Where it plugs in | Why later |
|---|---|---|---|
| 1 | **Archive closed tickets.** CARs that stay Closed or Cancelled for N days (for example 90) move out of the working list. Suggested by an interviewer. | Domain: `IsArchived`/`ArchivedAt` on the CAR, only allowed from final statuses. Application: `ArchiveClosedCars` use case plus a filter on the list query (default hides archived, an "Include archived" option shows them). Infrastructure: a scheduled background job (`BackgroundService`). | The list is small in a demo. Archiving must keep history, attachments and the audit trail intact and read-only. |
| 2 | Real email notifications | New `INotificationSender` port in Application, SMTP/Graph adapter in Infrastructure | MVP writes notification rows and a log file |
| 3 | Teams notifications | Same port, second adapter | Needs tenant setup |
| 4 | Azure Blob storage for attachments | `IFileStore` port, Blob adapter | MVP uses a private local folder |
| 5 | Google sign-in | Access slice, external login provider | MVP uses seeded local users |
| 6 | Application Insights / OpenTelemetry | Web layer logging and tracing setup | MVP logs to console and file |
| 7 | Reminders for overdue actions | Scheduled job in Infrastructure calling an Application use case | Needs the scheduler from item 1 |
| 8 | EF Core migrations instead of `EnsureCreated` | Infrastructure, see ADR 0002 | Schema is still moving |
| 9 | Paged and searchable CAR list, export to CSV | Raise slice | Not required to demonstrate the workflow |

## Archiving rules to agree before building item 1
- Only Closed or Cancelled CARs can be archived; nothing is deleted.
- History rows stay immutable and still show when an archived CAR is opened.
- Archiving is itself recorded in the history (`IActivityRecorder`).
- Un-archiving is an Approver-only action, also recorded.
