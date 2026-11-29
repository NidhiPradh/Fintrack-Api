# FinTrack.API (.NET 8, raw SQL, no EF)

## Run
1. Create database `fintrackdb`, run `Database/01_schema.sql` in pgAdmin.
2. Edit `appsettings.json` (connection string + a 32+ char `Jwt:Secret`; use user-secrets/env vars in real environments).
3. `dotnet restore && dotnet run` then open `/swagger`.

## Layers
Controllers -> Services (business rules) -> Repositories (SQL) -> `IDbExecutor` (only class touching Npgsql) -> PostgreSQL.
`IUnitOfWork` provides atomic multi-statement operations; `IDbExecutor` auto-enlists in the active transaction.
