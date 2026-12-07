# Project 1 - CEMS traceability and acceptance evidence

## Requirement status legend

- `PLANNED`: implementation is scheduled.
- `DEFERRED`: work has an approved explicit deferral.
- `PARTIAL`: only part of the implementation or evidence is complete.
- `IMPLEMENTED-UNVERIFIED`: implementation exists, but the check remains outstanding.
- `VERIFIED FOR LESSON SLICE`: a bounded behavior was observed successfully.
- `FAILED`: an executed check did not meet its expected result.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-001`, `FR-SRH-001`-`FR-SRH-009`, `AC-001` | [EventsController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/EventsController.cs), [EventSearchViewModel.cs](/D:/fullstack/CampusEvents/src/CampusEvents/ViewModels/EventSearchViewModel.cs), and event Index/Details Razor | 2026-12-07: catalog tests passed search, Category filtering, 10/25/50 paging, normalized page boundaries, invalid page size, Details 404, and capacity model cases. `/Events` returned 200 and an unknown route returned 404. | VERIFIED FOR LESSON SLICE | Live deployment and the 500-Event/2,000-Registration performance dataset remain pending. |
| `UC-002`, `FR-ACC-001`-`FR-ACC-007`, `AC-002` | [AccountController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/AccountController.cs), Identity cookies, and account Razor views | 2026-12-07: login, logout, anonymous redirect, role denial, generic login failure, external return URL fallback, and missing-antiforgery-token checks passed. `/Account/Login` returned 200 locally. | VERIFIED FOR LESSON SLICE | Duplicate registration and lockout behavior require additional HTTP evidence. |
| `UC-005`, `FR-EVT-001`-`FR-EVT-011`, `BR-EVT-001`-`BR-EVT-010`, `AC-003` | [EventsController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/EventsController.cs), event forms, lifecycle actions, and Event Razor views | 2026-12-07 direct lifecycle tests passed future Draft/Published boundaries and started-Event refusal. Owner/Edit/Delete and HTTP Publish/Cancel browser flows remain incomplete. | PARTIAL | Add real HTTP owner/edit/delete/publish/cancel cases. |
| `UC-003`, `UC-004`, `FR-REG-001`-`FR-REG-008`, `AC-004` | [RegistrationService.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Services/RegistrationService.cs), [RegistrationsController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/RegistrationsController.cs), and My Registrations | 2026-12-07 SQL tests passed Draft/Cancelled/started refusal, duplicate rejection, and final-seat competition. | VERIFIED FOR LESSON SLICE | Browser registration/cancellation and cross-workflow HTTP interleavings remain pending. |
| `BR-REG-002`-`BR-REG-004`, `BR-EVT-009`, `BR-CAT-001`-`BR-CAT-002`, `AC-005` | EF Core migrations, Registration transaction, unique indexes, and category guards | 2026-12-07: migrations and isolated GUID databases worked; last-seat competition passed; category uniqueness and referenced deletion protection passed. No forced lock-gate evidence was captured. | VERIFIED FOR LESSON SLICE | Controlled cross-session lock-gate evidence remains optional additional evidence. |
| `UC-006`, `FR-REG-009`, `FR-REG-010`, `AC-006` | [EventsController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/EventsController.cs) and [Registrations.cshtml](/D:/fullstack/CampusEvents/src/CampusEvents/Views/Events/Registrations.cshtml) | No owner/foreign/dual-role roster HTTP test has executed. | PARTIAL | Add owner, foreign, dual-role, and ordinary Participant boundary tests. |
| `UC-007`, `UC-008`, `FR-ADM-001`-`FR-ADM-007`, `AC-007` | [AdminController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/AdminController.cs), [AdminUsersController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/AdminUsersController.cs), [AdminCategoriesController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/AdminCategoriesController.cs), and Administrator Razor | 2026-12-07 direct tests passed Administrator cancellation and category restrictions. Role-grant/removal HTTP flows remain unexecuted. | PARTIAL | Live role-refresh and Administrator browser evidence is pending. |
| `NFR-REL-001`, `AC-008` | EF Core migrations and [IsolatedSqlServerDatabase.cs](/D:/fullstack/CampusEvents/tests/CampusEvents.Tests/IsolatedSqlServerDatabase.cs) | 2026-12-07: four migrations listed; isolated databases created, migrated, read, written, and cleaned. Host restart/redeploy persistence was not executed. | VERIFIED FOR LESSON SLICE | Approved redeploy persistence belongs to Lesson 10. |
| SRS section 11, `NFR-SEC-005`, `AC-009` | [HomeController.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Controllers/HomeController.cs), [Error.cshtml](/D:/fullstack/CampusEvents/src/CampusEvents/Views/Shared/Error.cshtml), and [ErrorViewModel.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Models/ErrorViewModel.cs) | Generic Error view is configured and shows no development guidance. No non-Development fault-injection HTTP test has executed. | IMPLEMENTED-UNVERIFIED | Add an isolated HTTP 500 fault and redaction assertion. |
| `AC-010` | [CampusEvents.Tests](/D:/fullstack/CampusEvents/tests/CampusEvents.Tests) | 2026-12-07 Release run: 37 passed, 0 failed. | VERIFIED FOR LESSON SLICE | SQL Server LocalDB and fixed-clock scenarios were executed locally. |
| `NFR-SEC-001` | `[Authorize]`, role checks, owner-scoped queries, and server-resolved Identity principal | Participant role probe passed with HTTP 403; missing-owner and foreign-route evidence remains incomplete. | PARTIAL | Complete direct owner/foreign/dual-role route matrix. |
| `NFR-SEC-002` | ASP.NET Core Identity password handling | Real Identity authentication tests passed. Password hash and lockout threshold behavior were not inspected. | IMPLEMENTED-UNVERIFIED | Verify persisted hashes and lockout policy. |
| `NFR-SEC-003` | POST actions and `[ValidateAntiForgeryToken]` | Logout missing-token rejection and valid logout passed. Complete route audit remains pending. | PARTIAL | Audit every state-changing POST and execute negative cases. |
| `NFR-SEC-004` | User Secrets ID, Development configuration, environment-variable convention, and ignored local settings | No credential value was found in source; production secrets are not committed. | VERIFIED FOR LESSON SLICE | Hosting secret-store and principal separation remain blocked on a host. |
| `NFR-PER-001` | Public catalog and Details routes | `/Events` and `/Account/Login` returned HTTP 200 locally. No representative 500-Event/2,000-Registration timing run was performed. | PARTIAL | Measure the approved dataset in the approved environment. |
| `NFR-PER-002` | EF Core composed filter/count/order/paging query | 55-row 10/25/50 paging and search/filter behavior passed. Generated SQL observation was not retained. | IMPLEMENTED-UNVERIFIED | Capture SQL/query evidence. |
| `NFR-USA-001`-`NFR-USA-004` | Razor navigation, feedback, validation, and confirmation pages | Automated HTTP tests observed redirects and feedback. No representative actor/browser task matrix was performed. | PARTIAL | Perform manual browser tasks. |
| `NFR-ACC-001`-`NFR-ACC-003` | Semantic Razor markup and paging controls | Not observed through keyboard or accessibility tooling. | PARTIAL | Record labels, headings, keyboard operation, and paging-state checks. |
| `NFR-REL-002`, `NFR-REL-003` | Transactional Registration capacity and validation guards | Duplicate/status/started/last-seat tests passed; committed final count never exceeded capacity. Cross-workflow HTTP interleavings remain pending. | VERIFIED FOR LESSON SLICE | Selected invariants are verified, not every schedule. |
| `NFR-COM-001`, `NFR-COM-002` | Razor views and project-owned CSS | Local HTML rendered; no mobile/desktop browser matrix was executed. | PARTIAL | Record browser names, versions, and viewport widths. |
| `AC-011` | Combined security, usability, accessibility, reliability, compatibility, and performance evidence | Automated security/reliability evidence is partial; usability, accessibility, compatibility, and performance evidence remain open. | PARTIAL | Close the corresponding NFR rows. |
| `AC-012` | [CI workflow](/D:/fullstack/CampusEvents/.github/workflows/campus-events-ci.yml), [Release ZIP](/D:/fullstack/CampusEvents/artifacts/campus-events-release.zip), and publish output | Local Release build/publish succeeded; artifact SHA-256 is `c86c0f7534074fd5c77f7398afabd9df7b993b0c68d15c47ba1efbd17ee61aee`. No GitHub Actions run or live deployment exists. | PARTIAL | Run approved CI/CD and live host smoke checks. |
| `AC-013` | [README.md](/D:/fullstack/CampusEvents/README.md), repository layout, migrations, and tests | README commands, LocalDB migrations, Release build, and 37-test suite were observed locally. | VERIFIED FOR LESSON SLICE | Production setup remains Lesson 10 work. |

## Evidence context

- Date: 2026-12-07
- SDK: .NET 10, `net10.0`
- Database: SQL Server LocalDB `(localdb)\MSSQLLocalDB`
- Test isolation: GUID-named databases created from migrations
- Fixed test clock: UTC-04 convention
- Commit inspected: `f929133291cbc555c2dd09d249aadea5f419f524`
- Working tree: implementation and test changes remain uncommitted

## Observed commands

- `dotnet test CampusEvents.slnx -c Release`: 37 passed, 0 failed
- `dotnet build CampusEvents.slnx -c Release --no-restore`: succeeded, 0 errors
- `dotnet ef migrations list --project src/CampusEvents/CampusEvents.csproj`: 4 migrations
- `/Events`: HTTP 200
- `/Account/Login`: HTTP 200
- Unknown route: HTTP 404
