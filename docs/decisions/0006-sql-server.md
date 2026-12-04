# 0006 SQL Server LocalDB for the app, SQLite for tests
Status: accepted. Replaces the database choice in [0002](0002-sqlite-and-database-creation.md); `EnsureCreated` and the "drop the database after model changes" rule still apply.

**Decision.** The app uses SQL Server (LocalDB by default, database `CarDb`). `Database:Provider` selects the provider: `SqlServer` (default) or `Sqlite`. Automated tests set `Sqlite` so CI needs no server. Table mappings avoid provider-specific features, so both providers accept the same model.

**Consequences.** Run `sqllocaldb info` to check LocalDB. The database and tables appear in SSMS on first start of the app in Development.
