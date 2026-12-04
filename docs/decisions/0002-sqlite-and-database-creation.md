# 0002 SQLite, created at startup for now
Status: accepted (temporary)

**Decision.** SQLite file, one `CarDbContext`, tables contributed by slices. In Development and Testing the host calls `EnsureCreated()`.
**Follow-up.** When the first slice needs a real schema history, the tech lead switches to EF Core migrations and removes `EnsureCreated`. Until then, delete `car.db` after model changes.
