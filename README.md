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

## Azure deployment

The repository includes:

- a reusable CI quality gate;
- OIDC application deployment via `.github/workflows/cems-deploy-azure.yml`;
- operator-authorized infrastructure preview/apply via `.github/workflows/cems-provision-azure.yml`;
- a cost-constrained candidate Bicep template at `infrastructure/main.bicep`.

Deployment requires protected GitHub `production` and `infrastructure` environments, repository or environment variables for resource names, Azure federated identities, and no Azure client secret. Provisioning remains a manual approval: dispatch the infrastructure workflow, review the what-if output, then dispatch the same commit with `apply=true`. Database migration remains a separately authorized DBA operation; do not run it from web startup or the application deployment job.

## Operational documentation

- [Project 1 traceability](docs/Project1-Traceability.md)
- [Production readiness](docs/Production-Readiness.md)
- [Deployment operations SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)