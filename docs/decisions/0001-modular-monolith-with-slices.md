# 0001 Modular monolith with five vertical slices
Status: accepted. The code layout is refined by [0004](0004-clean-architecture.md).

**Context.** Five people build in about three hours and must not block each other.
**Decision.** One deployable host. The product is split into five slices (Access, Raise, Workflow, Evidence, Activity), each with one owner.
**Consequences.** Independent ownership and merge-friendly diffs. Isolation is enforced by an architecture test (see 0004).
