# SIMS support documentation

Sources: `README.md`, `SIMS.Web/appsettings.json`, `SIMS.Web/Properties/launchSettings.json`, the project files and
`SIMS.Persistence/Data/DbInitializer.cs` at commit `441d33f`.

## 1. Requirements

| Item | Requirement |
|---|---|
| .NET SDK | .NET 8 (`TargetFramework` is `net8.0`) |
| Database | SQL Server Developer, Express or LocalDB |
| EF Core command-line tool | `dotnet-ef`, only for the manual migration command |
| Optional | Python 3 (`scripts/run_tests_with_evidence.py`), PowerShell (`scripts/coverage.ps1`) |

## 2. Connection string

Set it in `SIMS.Web/appsettings.json` (placeholders only, never commit a real password):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=<SERVER_NAME>;Database=<DATABASE_NAME>;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=<DATABASE_NAME>;Trusted_Connection=True;TrustServerCertificate=True`

SQL Server authentication: `Server=<SERVER_NAME>;Database=<DATABASE_NAME>;User Id=<USER>;Password=<PASSWORD>;TrustServerCertificate=True`

It can also be set with the environment variable `ConnectionStrings__DefaultConnection`.
`appsettings.Development.json` overrides `appsettings.json` when `ASPNETCORE_ENVIRONMENT=Development`, so change the server name there too.

## 3. Commands (run from the `Project_SIMS` folder)

| Step | Command |
|---|---|
| Restore | `dotnet restore SIMS.sln` |
| Build | `dotnet build SIMS.sln` |
| Migrate (manual) | `dotnet ef database update --project SIMS.Persistence --startup-project SIMS.Web` |
| Run | `dotnet run --project SIMS.Web` |
| Test | `dotnet test SIMS.sln` |
| Test with coverage | `dotnet test SIMS.sln --settings coverlet.runsettings --collect:"XPlat Code Coverage"` |

Migration and seeding also run automatically when the application starts (`DbInitializer`).
Large data set (10,000 students, 500 courses, 100,000 enrolments): set the environment variable `Seed__LargeDataset__Enabled=true` and run the application.

## 4. Local address

`launchSettings.json`: `http://localhost:5187` (profile `http`), `https://localhost:7100` and `http://localhost:5187` (profile `https`).
`README.md` still mentions ports 5001/5000; the launch settings above are what `dotnet run` uses.

## 5. Demo accounts (created by `DbInitializer`, for local demonstration only)

| Role | E-mail | Password |
|---|---|---|
| Administrator | `admin@sims.com` | `Admin@123` |
| Faculty | `faculty@sims.com`, `faculty2@sims.com`, `faculty3@sims.com` | `Faculty@123` |
| Student | `student@sims.com`, `se11111@sims.com`, `se22222@sims.com`, `se33333@sims.com`, `se44444@sims.com`, `ba55555@sims.com`, `ba66666@sims.com`, `ba77777@sims.com`, `gd88888@sims.com`, `gd99999@sims.com` | `Student@123` |

A student added on the Add New Student page gets the account `<studentid>@sims.com` with the initial password `<StudentId>@Sims123`.

## 6. What was checked

On 11/12/2026 restore, build and the manual migration command ran successfully against a new LocalDB database
(build: 0 errors, 2 warnings, one of them NU1903 for the `AutoMapper` package). Tests: 417 passed of 417.
