# Campus Events

ASP.NET Core MVC application for browsing, managing, and registering for campus events.

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB or an approved SQL Server instance)
- Entity Framework Core CLI (`dotnet tool install --global dotnet-ef`)

## Setup

1. Restore dependencies:
   ```powershell
   dotnet restore
   ```
2. Configure `ConnectionStrings:DefaultConnection` in `src/CampusEvents/appsettings.Development.json` or with user secrets.
3. Apply migrations:
   ```powershell
   dotnet ef database update --project src/CampusEvents/CampusEvents.csproj
   ```
4. Run the application:
   ```powershell
   dotnet run --project src/CampusEvents/CampusEvents.csproj
   ```

Development startup seeds sample events and local accounts. Do not enable seeding in Production.

## Test

```powershell
dotnet test CampusEvents.slnx
```

The test suite includes catalog filtering/paging, authentication and role
authorization, registration capacity, lifecycle, category, and
administrator boundaries.

## Release

```powershell
dotnet build CampusEvents.slnx -c Release
dotnet publish src/CampusEvents/CampusEvents.csproj -c Release -o artifacts/CampusEvents-Release
```

The production connection string must be supplied as `ConnectionStrings__DefaultConnection` by the host. See the Lesson 9 and Lesson 10 documents in [docs/](docs/) for hardening and deployment controls.

## Operational documentation

- [Project 1 traceability](docs/Project1-Traceability.md)
- [Production readiness](docs/Production-Readiness.md)
- [Deployment operations SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)