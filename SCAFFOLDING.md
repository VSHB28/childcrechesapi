## EF Core scaffolding (PostgreSQL)

Quick commands to scaffold entities from the database. These are tailored for PowerShell and your current Npgsql setup.

### Prerequisites
- dotnet-ef installed (verified: 9.x). Check: `dotnet ef --version`
- Packages already present: `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Tools`

### Connection string (inline)
Replace with yours if needed:

```powershell
$cs = 'Host=43.243.79.40,49488;Database=postgres;Username=postgres;Password=Sa@123;Port=5432'
```

---

### Scaffold a single table (safe, into Scaffolded folders)
Writes a separate `TmpContext` to `Data/Scaffolded` and model(s) to `Models/Scaffolded` so your main context is untouched.

```powershell
dotnet ef dbcontext scaffold `
  $cs Npgsql.EntityFrameworkCore.PostgreSQL `
  --schema public `
  --table 'FlagValues' `
  --context 'TmpContext' `
  --context-dir 'Data/Scaffolded' `
  --output-dir 'Models/Scaffolded' `
  --data-annotations `
  --use-database-names `
  --no-onconfiguring `
  --force
```

To scaffold a different single table, change the `--table 'YourTableName'` value.

---

### Scaffold all tables (safe, into Scaffolded folders)
Keeps everything isolated in `Scaffolded` for comparison/merge.

```powershell
dotnet ef dbcontext scaffold `
  $cs Npgsql.EntityFrameworkCore.PostgreSQL `
  --schema public `
  --context 'TmpContext' `
  --context-dir 'Data/Scaffolded' `
  --output-dir 'Models/Scaffolded' `
  --data-annotations `
  --use-database-names `
  --no-onconfiguring `
  --force
```

---

### Scaffold all tables into existing context and models (overwrite)
Only use if you intend to update `ApplicationDbContext` and `Models` directly.

```powershell
dotnet ef dbcontext scaffold `
  $cs Npgsql.EntityFrameworkCore.PostgreSQL `
  --schema public `
  --context 'ApplicationDbContext' `
  --context-dir 'Data' `
  --output-dir 'Models' `
  --data-annotations `
  --use-database-names `
  --no-onconfiguring `
  --force
```

---

### Notes
- If the build fails due to a running app locking the output, stop the process and retry build:

```powershell
Get-Process ChildCreches -ErrorAction SilentlyContinue | Stop-Process -Force
dotnet build
```

- After using the safe `Scaffolded` approach, compare and merge changes into your existing models and `ApplicationDbContext`, then optionally delete `Data/Scaffolded/TmpContext.cs` and files under `Models/Scaffolded`.


