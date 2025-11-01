## EF Core scaffolding (PostgreSQL)

Quick commands to scaffold entities from the database. These are tailored for PowerShell and your current Npgsql setup.

### Scaffolding a DbContext and entity classes from an existing database

- dotnet ef dbcontext scaffold "Host=43.243.79.40,49488;Database=postgres;Username=postgres;Password=Sa@123;Port=5432" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context ApplicationDbContext --force --no-onconfiguring

