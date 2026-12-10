# **Project: Campus Events**
## **Lesson 10 — Cloud Deployment, DevOps, and Midterm Delivery**

Revision: 2026.11.29.2 (document version 2.0.0)

# Table of Contents

- [Review of Last Lesson](#review-of-last-lesson)
- [Learning Objectives](#learning-objectives)
- [SRS Requirements and Use Cases](#srs-requirements-and-use-cases)
- [Feature Preview](#feature-preview)
- [Design and Coding](#design-and-coding)
	- [Inspect the inherited solution and choose a deployment path](#inspect-the-inherited-solution-and-choose-a-deployment-path)
	- [Establish the release and cloud authority boundaries](#establish-the-release-and-cloud-authority-boundaries)
	- [Provision the Azure environment manually](#provision-the-azure-environment-manually)
		- [Step 1 — Enroll in the correct student subscription](#step-1--enroll-in-the-correct-student-subscription)
		- [Step 2 — Create one resource group](#step-2--create-one-resource-group)
		- [Step 3 — Create Azure SQL logical server and the free database](#step-3--create-azure-sql-logical-server-and-the-free-database)
		- [Step 4 — Configure restrictive SQL network access](#step-4--configure-restrictive-sql-network-access)
		- [Step 5 — Provision a limited CEMS SQL runtime identity and apply migrations](#step-5--provision-a-limited-cems-sql-runtime-identity-and-apply-migrations)
		- [Step 6 — Create the ASP.NET Core 11 Windows Web App on Free F1](#step-6--create-the-aspnet-core-11-windows-web-app-on-free-f1)
		- [Step 7 — Set production application configuration in App Service, not GitHub](#step-7--set-production-application-configuration-in-app-service-not-github)
	- [Complete the manual application deployment](#complete-the-manual-application-deployment)
	- [Implement the hybrid deployment path](#implement-the-hybrid-deployment-path)
		- [Check the repository and run the baseline locally](#check-the-repository-and-run-the-baseline-locally)
		- [Add the reusable GitHub Actions CI workflow](#add-the-reusable-github-actions-ci-workflow)
		- [Add the Azure deployment workflow with a CI prerequisite](#add-the-azure-deployment-workflow-with-a-ci-prerequisite)
		- [Configure passwordless GitHub-to-Azure deployment in Deployment Center](#configure-passwordless-github-to-azure-deployment-in-deployment-center)
		- [Verify failure gates, permissions, and evidence](#verify-failure-gates-permissions-and-evidence)
	- [Implement automated infrastructure provisioning and database deployment](#implement-automated-infrastructure-provisioning-and-database-deployment)
		- [Define the infrastructure contract](#define-the-infrastructure-contract)
		- [Bootstrap GitHub-to-Azure trust](#bootstrap-github-to-azure-trust)
		- [Add an explicitly initiated provisioning workflow](#add-an-explicitly-initiated-provisioning-workflow)
		- [Automate configuration and schema preparation](#automate-configuration-and-schema-preparation)
		- [Integrate the complete deployment gate](#integrate-the-complete-deployment-gate)
	- [Implement AI agent-assisted deployment using Codex Web](#implement-ai-agent-assisted-deployment-using-codex-web)
- [Discussion](#discussion)
	- [Manual release, continuous delivery, and continuous deployment](#manual-release-continuous-delivery-and-continuous-deployment)
	- [Infrastructure as Code and reproducibility](#infrastructure-as-code-and-reproducibility)
	- [Identity, schema evolution, and recovery](#identity-schema-evolution-and-recovery)
	- [Agentic engineering and accountability](#agentic-engineering-and-accountability)
- [Verification and Validation](#verification-and-validation)
	- [Automated](#automated)
	- [Manual](#manual)
		- [Demonstrate persistence and access boundaries on the deployed URL](#demonstrate-persistence-and-access-boundaries-on-the-deployed-url)
	- [SRS traceability matrix update with evidence](#srs-traceability-matrix-update-with-evidence)
	- [Rehearse the midterm demonstration and architectural defense](#rehearse-the-midterm-demonstration-and-architectural-defense)
- [Exercises](#exercises)
	- [Exercise: compare deployment approaches](#exercise-compare-deployment-approaches)
	- [Exercise: diagnose a blocked release](#exercise-diagnose-a-blocked-release)
	- [Exercise: review an AI-generated infrastructure change](#exercise-review-an-ai-generated-infrastructure-change)
	- [Exercise: rehearse recovery](#exercise-rehearse-recovery)
- [Troubleshooting Common Problems](#troubleshooting-common-problems)
	- [Azure hosting problems](#azure-hosting-problems)
- [Checking Your Understanding](#checking-your-understanding)
- [Summary](#summary)
- [Checkpoint](#checkpoint)
	- [Record the release and plan cleanup after grading](#record-the-release-and-plan-cleanup-after-grading)
- [Next Lesson Preview](#next-lesson-preview)
- [Appendix](#appendix)
	- [Deployment artifact inventory](#deployment-artifact-inventory)
	- [References and implementation status](#references-and-implementation-status)

# Review of Last Lesson

In Lesson 9, you tested and hardened CEMS, checked its security, and prepared a Release package. You will now make that same application available on the Internet. You do not need to build a second application.

Keep your ASP.NET Core MVC/Razor, EF Core, SQL Server, Identity, and `TimeProvider` implementation. Deployment changes where the application runs, not its Event, Registration, Category, authorization or pagination rules.

The examples in this lesson use the CEMS naming and `net11.0` target reported for the current project. Before copying commands, verify your actual solution filename, project paths, SDK and EF Core tool version. If they differ, adjust the examples to match your repository. Do not change your target framework just to make a deployment command work. Confirm that Azure supports your runtime; if it does not, investigate a compatible self-contained publish and test it before deploying.

# Learning Objectives

By the end of this lesson, you should be able to:

1. **Distinguish** manual, hybrid, automated, and AI agent-assisted deployment.
2. **Explain** cloud resource groups, App Service plans, Web Apps, SQL logical servers, and databases.
3. **Provision** an approved Azure environment with cost and network boundaries.
4. **Publish and deploy** a tested Release artifact manually.
5. **Implement and interpret** Infrastructure as Code (IaC), OIDC, CI and gated CD.
6. **Coordinate** reviewed schema changes with application releases using separate authorities.
7. **Evaluate** AI-generated deployment artifacts and retain reproducible evidence.
8. **Verify** deployed workflows, persistence, security, recovery readiness, and SRS acceptance.
9. **Defend** the deployed architecture and its operational trade-offs in the midterm demonstration.

# SRS Requirements and Use Cases

Use the inherited authorized SRS v1.4.0 including CR-005, subject to the document-control reconciliation noted in Lesson 9. Deployment does not introduce new functional requirements.

| SRS reference | Required behavior / constraint | Lesson contribution |
| --- | --- | --- |
| `UC-001`–`UC-008`; `AC-001`–`AC-007` | Approved actor workflows | Verify on the deployed URL. |
| `NFR-SEC-001`–`NFR-SEC-005`; `AC-009` | Authorization, protected writes, secrets, safe errors | Verify application and hosting boundaries. |
| `NFR-REL-001`–`NFR-REL-003`; `AC-008` | Persistence, atomicity and capacity | Recheck persisted data and inherited concurrency evidence. |
| `AC-010` | Executed critical automated tests | Retain CI test results for the deployed commit. |
| `AC-011` | Required system qualities | Carry forward Lesson 9 evidence and repeat host-dependent checks. |
| `AC-012` | Approved deployed environment and end-to-end demonstration | Record live deployment and acceptance evidence. |
| `AC-013` | Reproducible setup and execution documentation | Finalize README, SOP and deployment artifacts. |

IaC, OIDC, AI assistance and operational controls are engineering activities; do not assign them invented SRS identifiers. Record their results in `docs/Production-Readiness.md`.

# Feature Preview

**Cloud computing** means using computing resources over the Internet. Instead of running CEMS only on your computer, you will host it in Azure so that other users can open it in a browser.

**Deployment** means installing and configuring an application in its target environment. **Provisioning** means creating the resources that the application needs. **DevOps** connects development, testing, delivery and operation so that changes can reach users safely and repeatedly.

```mermaid
flowchart TD
    A[User browser] <-->|HTTPS| B[Azure App Service: CEMS MVC application]
    B <-->|EF Core and encrypted SQL| C[Azure SQL Database]
```

App Service runs your controllers and views. Azure SQL stores Events, Categories, Registrations and Identity records. These are separate resources: replacing the application files must not erase the database.

A Visitor opens the catalog, a Participant registers for an Event, an Organizer manages owned Events, and an Administrator performs approved administrative operations. The records remain available after a normal redeployment.

```text
Source commit → build and tests → Release ZIP → deploy → verify live application
```

You will compare four ways to reach this result:

```mermaid
flowchart TD
    M[Manual: you provision and deploy] --> Z[Azure CEMS]
    H[Hybrid: you provision, pipeline deploys] --> Z
    A[Automated: pipeline provisions and deploys] --> Z
    C[AI agent: Codex develops automation] --> P[GitHub Actions executes automation] --> Z
```

After deploying, capture your own screenshot of the HTTPS catalog with fictional Events and paging controls. Do not include private data or credentials.

# Design and Coding

## Inspect the inherited solution and choose a deployment path

From the solution root, in the terminal:

```cmd
git status --short
git show -s HEAD
dotnet --info
dotnet test
```

Confirm the Lesson 9 checkpoint and commit any approved outstanding changes before creating the new branch:

```cmd
git switch -c lesson-10
```

| Path | Infrastructure | Application release | Human responsibility |
| --- | --- | --- | --- |
| Manual | Portal | Operator uploads tested ZIP | Execute and verify each step |
| Hybrid | Portal | GitHub Actions | Provision, migrate and authorize |
| Automated | IaC and scripts | GitHub Actions | Bootstrap trust, approve costs and releases |
| AI agent-assisted | Agent authors or revises IaC | Pipeline executes approved changes | Review agent output and authorize actions |

Use one approved resource group and one database. Do not create four billable environments to compare the paths. The AI agent path is a way to implement automation, not a distinct hosting platform. Use the manual path to understand the individual operations, then compare it with the automation paths. Follow the deployment path required by your assignment. Record which paths were actually executed.

**Before you begin:** The listings are reference implementations, not proof of a successful Azure deployment. The fully automated path is an advanced implementation exercise with unfinished repository-specific scripts. Test changes in an authorized disposable environment and record what actually works.

## Establish the release and cloud authority boundaries

A resource group organizes related resources. An App Service plan supplies hosting capacity; the Web App runs CEMS. A SQL logical server controls access to Azure SQL databases. The database stores the application records independently of the deployed ZIP.

Think of permissions as separate keys. One key creates Azure resources, another uploads the application, another changes database tables (migrations), and another lets CEMS read and write records while running. A CEMS Administrator manages application features, not Azure. Permission to create a database in Azure does not automatically allow you to read its records. Keep these permissions separate so a compromised application cannot change its own schema or cloud infrastructure.

Before creating resources, confirm the full student subscription, allowed region, free offers, budget, runtime compatibility, production time policy, key custody, and safe production Administrator bootstrap. Stop when any required decision is unresolved. Never enable Development seeding on a public host.

## Provision the Azure environment manually

This shared setup uses the Azure Portal to prepare resources for both manual and hybrid deployment. It hosts the **existing ASP.NET Core MVC/Razor, EF Core, SQL Server, and Identity** application. Verify every resource's subscription, region, price, identity, and live results. Azure can change menu labels and available SKUs; use the referenced Microsoft documentation when the portal differs. **Do not treat the $100 student credit as proof that a resource is free.** This procedure is intended for the full **Azure for Students** offer, not **Azure for Students Starter**.

### Step 1 — Enroll in the correct student subscription

1. Open [Azure for Students](https://azure.microsoft.com/free/students/), select **Start free**, and authenticate/verify with an eligible institutional identity. Microsoft currently lists **$100 credit for 12 months**, no credit card required, and student-verification requirements. Eligibility decisions belong to Microsoft, not the course.
2. Open [Azure portal](https://portal.azure.com). Search **Subscriptions** and confirm the displayed **Subscription name** is **Azure for Students**, its status is active, and its subscription ID is recorded **privately**. Do not mistake **Azure for Students Starter** for the full offer.
3. In **Cost Management + Billing** / **Cost Management**, inspect available credit and create a small budget with alerts, such as $5 and $10, when your subscription permits it. Alerts are warnings, **not** a hard spending cap. Only create authorized resources. [Budget guidance](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets).
4. Decide on a supported region for **both** Web App and Azure SQL (for example, a U.S. region available to your subscription). **Region and pricing options are not guaranteed**. Record the choice and approved cost before creation.

### Step 2 — Create one resource group

1. In the Azure portal search, enter **Resource groups** → **Create**.
2. Select the **Azure for Students** subscription, use a distinctive name such as `rg-cems-<student-alias>`, select the approved region, and choose **Review + create** → **Create**.
3. Keep the application, App Service plan, SQL logical server, and SQL database in this group for simple inventory and controlled teardown. Confirm the subscription on every resource wizard; the portal can retain a previously selected subscription.

### Step 3 — Create Azure SQL logical server and the free database

A logical server is the Azure resource that controls database access. It is not a virtual machine you maintain. Create an empty database on that server for CEMS.

1. Search **SQL databases** → **Create**. Choose your student subscription and the CEMS resource group. Set **Database name** to `cemsdb` (or another unambiguous name). Do not select SQL Managed Instance or a SQL Server virtual machine.
2. For **Server**, select **Create new**. Supply a globally unique lowercase SQL logical server name, the approved region, **SQL authentication** for this teaching path, an administrator login that is **not** `sa` and is **not** an application account, and a strong private password. Record the server's final FQDN, such as `<sql-server>.database.windows.net`. Keep these administrator credentials outside GitHub and outside recordings.
3. In **Compute + storage**, select the displayed **Free offer / Free database** option when eligible. Verify **General Purpose, serverless**, a limit of **100,000 vCore-seconds, 32 GB data, and 32 GB backup per database per month**, and choose **Auto-pause the database until next month** when the free allowance is exhausted. Do **not** select **Continue using database for additional charges** for this assignment.
4. If the portal **does not display a genuine free offer** for the selected subscription, **stop** and obtain an authorized fallback; do not silently create Basic, Standard, Hyperscale, or ordinary billable serverless SQL. The free-offer CLI equivalent includes `--use-free-limit true --free-limit-exhaustion-behavior AutoPause`; omitting `--use-free-limit` creates a billable database. Azure for Students **Starter** is explicitly excluded from the SQL free offer. The regular **Azure for Students** account is a separate offer, but eligibility must still be confirmed in the create wizard.
5. On **Networking**, prefer **Public endpoint** with **Selected networks** and only approved firewall rules for this low-cost educational configuration. Do **not** broadly enable **Allow Azure services and resources to access this server** by default; this permits traffic from much more than your own web app. Leave optional paid services (such as additional advanced threat-protection tiers, monitoring workspaces, geo-redundant add-ons, and other separately priced features) disabled unless explicitly required and budgeted.
6. Under **Additional settings**, select an empty database (not an unrelated sample). Inspect **Review + create** carefully, including cost/free-offer status, region, limits, and subscription. Create the database; open its **Overview** and record the logical server name and the free-offer choice (never credentials).

**Free-tier caveat:** The free Azure SQL database can auto-pause due to inactivity and can become **unavailable until the next calendar month** if its monthly free allocation is exhausted. The free offer has no production SLA and is intended for proof-of-concept workloads. Do not enable billable overages merely to rescue a demonstration; report the blocker early if your resource becomes unavailable.

### Step 4 — Configure restrictive SQL network access

A firewall decides which network addresses may connect to SQL. Your computer needs temporary access to prepare the database, and the Web App needs access to read and write records. TCP port 1433 is the usual SQL connection port; TLS encrypts the connection. An outbound IP address identifies the source of a connection from the Web App.

1. Open the **SQL server** resource associated with the database → **Networking** → **Public access**. Select **Selected networks**. Use **Add your client IPv4 address** to allow the specific public IP of the machine that performs the reviewed migration. Save the rule. The client IP can change on school/home networks.
2. After creating the Web App in Step 6, return here and add the Web App's **current outbound IPv4 addresses** (find them in Web App → **Properties**, or use the documented `outboundIpAddresses` property). Save each required IP-specific firewall rule so the hosted app can reach Azure SQL.
3. Keep the firewall closed to arbitrary Internet sources. App Service outbound IP sets can change when resources or plans change; connection failures after those changes require a fresh inspection. F1 does not supply the more expensive private-network design used by many production installations.
4. SQL connections normally use TCP **1433** with TLS encryption. If campus networking blocks outbound 1433, use an authorized network instead of disabling TLS, setting `TrustServerCertificate=True`, or adding public `0.0.0.0` firewall access.

### Step 5 — Provision a limited CEMS SQL runtime identity and apply migrations

EF Core migrations describe changes to database tables and relationships. Apply them before running the new application. An idempotent script checks which migrations already ran so it can skip those changes. The runtime identity is the account CEMS uses for everyday database operations, not for creating tables.

**Before the first application deployment**, the Azure SQL schema must match the accepted EF Core migrations. The Lesson 09 migration SOP has the authoritative backup, target confirmation, approval and recovery steps; **do not** run automated production migrations in the HTTP process or GitHub deploy job.

1. From the existing code, generate an **idempotent migration script** for review (use the local terminal from the solution root):

```cmd
dotnet ef migrations script --idempotent --project .\src\CampusEvents\CampusEvents.csproj ^
	--startup-project .\src\CampusEvents\CampusEvents.csproj -o .\artifacts\cems-idempotent.sql
```

2. Review the generated SQL for the expected tables, Identity tables, indexes and foreign keys. EF Core uses `__EFMigrationsHistory` to remember which migrations have already been applied. Confirm the target database before executing the script. Apply the reviewed migrations with the separately approved **SQL administrator/migrator identity** through the established local EF CLI or authorized deployment procedure. A private, temporary `ConnectionStrings__DefaultConnection` value pointing to the verified Azure SQL database may be supplied to the migration process. **Never display that value in the demonstration, commit it, send it to GitHub Actions, or run the tests against this database.** Remove the temporary setting after migration. If using the existing EF command, run it from the solution root **only after the approval and database identity checks**:

```cmd
dotnet ef database update --project .\src\CampusEvents\CampusEvents.csproj ^
	--startup-project .\src\CampusEvents\CampusEvents.csproj -- --environment Production
```

3. Using the Azure SQL **Query editor** or an authorized SQL client while authenticated as the SQL administrator, create a **contained database user** solely for CEMS runtime reads/writes. The following is illustrative SQL; generate the runtime password privately and execute it only in the verified `cemsdb` database:

```sql
CREATE USER [cems_runtime] WITH PASSWORD = '<unique-strong-runtime-password>';
ALTER ROLE db_datareader ADD MEMBER [cems_runtime];
ALTER ROLE db_datawriter ADD MEMBER [cems_runtime];
```

`CREATE USER` creates an account inside this database. `db_datareader` permits reading records and `db_datawriter` permits inserting, updating and deleting records. These roles do not grant permission to change the database structure.

4. The CEMS web app uses this **runtime-only database user**, not the SQL logical server administrator. The runtime user must not receive `db_owner`, schema DDL, server administration privileges, or production migration access. Confirm the permissions against actual runtime queries. A student demonstration may bootstrap the schema using the SQL logical server administrator with explicit authorization, but the running application must not retain those credentials.
5. The application must have an authorized way to initialize a real Administrator account in the hosted environment; the Development-only seeder from Lesson 04 is **not** a production bootstrap plan. Do not turn on Development seed credentials in Production or expose an unprotected administrator-creation endpoint. If no safe bootstrap mechanism exists, document the blocker and obtain the course-approved procedure before testing UC-007/UC-008.

### Step 6 — Create the ASP.NET Core 11 Windows Web App on Free F1

1. Search **App Services** → **Create** → **Web App**. Set the correct subscription, existing resource group, and a globally unique app name such as `cems-<student-alias>-<suffix>`; the default public URL becomes `https://<app-name>.azurewebsites.net`.
2. Select **Publish: Code**, **Runtime stack: .NET 11 (if available)**, **Operating system: Windows**, and the approved region. Verify the runtime supports your actual target. If .NET 11 is not listed, stop and validate a self-contained Windows publish before continuing; do not select .NET Framework 4.x.
3. Under **App Service Plan**, create or select a **Windows Free F1** plan. Confirm the **Review + create** summary actually says **Free F1** with no recurring plan charge. If F1 is unavailable due to region, quota, or subscription restrictions, **stop** and ask for an approved region or host. Do not accept a default paid Basic/Standard/Premium plan.
4. Do not automatically enable paid Application Insights / Log Analytics or unrelated add-ons. Create the Web App and open its **Overview**. Its built-in `azurewebsites.net` HTTPS endpoint is sufficient for this assignment. **HTTPS Only** must be enabled in App Service configuration.
5. Free F1 is a shared-resource learning plan with CPU/time quotas and cold starts; it is not a production SLA. Do not enable paid features merely to eliminate a startup delay. Record the F1 quota/region and ensure the app is available when grading occurs.

### Step 7 — Set production application configuration in App Service, not GitHub

A connection string tells EF Core where the database is and how to connect. Environment variables let Azure supply settings without putting passwords in your source code. Production is the environment used by the public application; it must not expose development diagnostics or seed credentials.

Open the Web App → **Settings → Environment variables → App settings** (the portal label may differ slightly). Create or confirm:

| App-setting name | Value / rule |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | Azure SQL **runtime** connection string shown below, supplied privately |
| Existing application-required settings | Only nonsecret, reviewed Production values established by Lessons 01–09 |

Use a runtime connection-string form like:

```text
Server=tcp:<sql-server>.database.windows.net,1433;Initial Catalog=cemsdb;User ID=cems_runtime;Password=<runtime-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

`ConnectionStrings__DefaultConnection` is the double-underscore environment-variable form consumed by ASP.NET Core's `GetConnectionString("DefaultConnection")`; **do not** accidentally name it `DefaultConnection` alone. Store it in Azure App Service **App settings**, not a committed `appsettings.Production.json` or GitHub repository secret. If using the App Service **Connection strings** tab instead, name the entry `DefaultConnection`, select **SQLAzure**, and verify the ASP.NET Core configuration provider resolves it; use one convention consistently. Save/Apply the settings and allow the host to restart.

This learning baseline uses a limited SQL-authenticated runtime user to make the deployment steps reproducible. For higher-assurance production hosting, prefer managed identity plus Azure SQL Microsoft Entra authorization/Key Vault, after you have learned and verified that configuration. Treat App Service configuration readers as privileged: values are encrypted in the platform but still readable to authorized operators.

**Checkpoint:** Your resource group, SQL schema, runtime account, Web App and production settings are ready. Return to Step 4 to add the Web App outbound addresses and remove temporary migration access when no longer needed. Choose manual or hybrid deployment next.

## Complete the manual application deployment

Complete Steps 1–7 above. You now have a host and database but still need to upload the application. Install [Azure CLI](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli-windows) if necessary (`winget install --exact --id Microsoft.AzureCLI`), reopen the terminal, and check `az version`. Disable any existing automatic deployment trigger for the duration of the approved manual exercise so that two releases cannot race.

From the solution root, after successful regression tests:

```cmd
dotnet publish .\src\Cems\Cems.csproj -c Release -o .\artifacts\Cems-Release
mkdir artifacts 2>nul
tar -a -cf .\artifacts\cems-release.zip -C .\artifacts\Cems-Release .
certutil -hashfile .\artifacts\cems-release.zip SHA256
```

`dotnet publish` creates the runnable application files. `tar` packages those files into a ZIP. `certutil` calculates a SHA-256 checksum, a fingerprint of the file that lets you detect changes. Record the commit and digest. In the approved Web App, use the authenticated App Service deployment interface if available, or execute the following Azure CLI command manually after signing in. Replace the example resource names with the verified names; do not put passwords in the command.

```cmd
az login
az account set --subscription "Azure for Students"
az account show --output table
az webapp deploy --resource-group rg-cems-example --name cems-example --src-path .\artifacts\cems-release.zip --type zip
```

You initiate each step; using a CLI does not by itself make deployment automated. Verify the actual deployment result and open the HTTPS catalog. If a ZIP upload succeeds but the catalog returns HTTP 500, inspect the protected startup logs, schema and connection configuration rather than republishing blindly.

**Checkpoint:** The tested artifact is deployed manually, its digest and commit are recorded, and the live application passes the selected checks. Do not tear down the resource group until all selected paths and grading are complete.


## Implement the hybrid deployment path

Continuous Integration (CI) automatically builds and tests changes. Continuous Delivery keeps a tested package ready for release; Continuous Deployment releases eligible changes automatically. A GitHub Actions workflow is a YAML file containing jobs (groups of work) and steps (individual operations). A runner is the computer that executes them. In this path you prepare Azure manually, but GitHub Actions uploads the tested application.

The existing release checklist distinguishes building, testing, publishing, deploying, and verifying. In this checkpoint, make those boundaries **executable**. The two workflows below use the example `net11.0` solution and its disposable SQL Server/LocalDB test fixture; they do not introduce a second application or replace the existing database migration review.

**Learning outcomes:** Trace what triggers each workflow; interpret a failing relational test; distinguish a tested Release package from a running application; show why a failing CI job prevents deployment; and identify who may deploy, change SQL schema, or read secrets. The published application must be the same source revision validated by CI.

### Check the repository and run the baseline locally

From the solution root, verify the inherited structure and run the full suite **before** adding a workflow:

```cmd
dotnet --version
dotnet restore .\Cems.slnx
dotnet build .\Cems.slnx -c Release --no-restore
dotnet test .\tests\Cems.Tests\Cems.Tests.csproj -c Release --no-build
```

The example solution layout is `Cems.slnx`, `src/CampusEvents/Cems.csproj`, and `tests/Cems.Tests/Cems.Tests.csproj`. The tests create GUID-named **disposable** relational databases; on Windows they use SQL Server LocalDB unless the explicitly approved `CEMS_TEST_SQLSERVER` connection to `master` is configured. **Never** point that variable at a live application database. Record actual passing/failing results rather than claiming that authored tests have run.

### Add the reusable GitHub Actions CI workflow

Inspect the inherited **`.github/workflows/cems-ci.yml`**. If it is absent, create it using the complete reference below. GitHub YAML indentation must use spaces; do not replace these with tab characters. A pull request to `main` runs the CI job directly; the CD workflow invokes the same CI job after a push to `main`. `workflow_dispatch` permits a manually requested test run.

```yaml
# CEMS Lesson 10: CI quality gate and reusable Release build.
# PRs run this directly; the deployment workflow invokes it again on main.
name: CEMS CI

on:
  pull_request:
    branches: [main]
  workflow_dispatch:
  workflow_call:

permissions:
  contents: read

jobs:
  build-test-publish:
    runs-on: windows-2025
    timeout-minutes: 35
    steps:
      - name: Check out repository
        uses: actions/checkout@v7

      - name: Install .NET 11 SDK
        uses: actions/setup-dotnet@v6
        with:
          dotnet-version: '11.0.x'

      - name: Start SQL Server LocalDB for isolated CEMS tests
        shell: pwsh
        run: |
          $cmd = Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue
          $exe = if ($cmd) { $cmd.Source } else { $null }
          if (-not $exe) {
            $exe = Get-ChildItem 'C:\Program Files\Microsoft SQL Server' -Filter SqlLocalDB.exe -Recurse -ErrorAction SilentlyContinue |
              Select-Object -First 1 -ExpandProperty FullName
          }
          if (-not $exe) {
            throw 'SQL Server LocalDB is unavailable on this runner. Use an approved runner image with LocalDB; never skip the relational tests.'
          }
          & $exe info MSSQLLocalDB 2>$null | Out-Null
          if ($LASTEXITCODE -ne 0) {
            & $exe create MSSQLLocalDB
            if ($LASTEXITCODE -ne 0) { throw 'LocalDB instance creation failed.' }
          }
          & $exe start MSSQLLocalDB
          if ($LASTEXITCODE -ne 0) { throw 'LocalDB instance startup failed.' }
          & $exe info MSSQLLocalDB

      - name: Restore solution
        run: dotnet restore .\Cems.slnx

      - name: Build Release
        run: dotnet build .\Cems.slnx -c Release --no-restore

      - name: Run real SQL Server relational and HTTP tests
        run: dotnet test .\tests\Cems.Tests\Cems.Tests.csproj -c Release --no-build --logger 'trx;LogFileName=CemsCi.trx' --results-directory .\test-results

      - name: Upload test-results evidence
        if: always()
        uses: actions/upload-artifact@v4
        with:
          name: cems-test-results-${{ github.run_id }}
          path: test-results/*.trx
          if-no-files-found: warn
          retention-days: 14

      - name: Publish the checked Release revision
        run: dotnet publish .\src\Cems\Cems.csproj -c Release --no-build -o .\publish

      - name: Package Release artifact and record SHA-256
        shell: pwsh
        run: |
          Compress-Archive -Path .\publish\* -DestinationPath .\cems-release.zip -Force
          $digest = (Get-FileHash .\cems-release.zip -Algorithm SHA256).Hash
          "Build commit: $env:GITHUB_SHA" | Out-File -FilePath $env:GITHUB_STEP_SUMMARY -Append
          "Release ZIP SHA-256: $digest" | Out-File -FilePath $env:GITHUB_STEP_SUMMARY -Append
          Write-Host "Release ZIP SHA-256: $digest"
          $digest | Set-Content .\cems-release.sha256

      - name: Upload Release artifact
        uses: actions/upload-artifact@v4
        with:
          name: cems-release-${{ github.sha }}
          path: |
            cems-release.zip
            cems-release.sha256
          if-no-files-found: error
          retention-days: 14
```

Read the workflow from top to bottom: `on` defines when it runs, `permissions` limits access, `runs-on` selects the runner, `uses` calls a reusable action, and `run` executes a command. The LocalDB step prepares a real SQL Server instance for disposable test databases. The TRX file records test results; the ZIP contains the application. `if: always()` preserves test evidence even after a failure.

**Why this workflow is specific to CEMS:** The Windows runner runs real SQL Server LocalDB-backed tests, not an in-memory EF substitute. It checks out the source, installs .NET 11, restores, builds in Release, tests, and produces a ZIP and checksum. Any failed step stops the job; the Release artifact is not uploaded as successful deployment input after a failed test. The test TRX artifact is retained even when a test fails. If LocalDB becomes unavailable on a newer runner image, diagnose or deliberately change the runner instead of skipping the database tests.

### Add the Azure deployment workflow with a CI prerequisite

Inspect the inherited **`.github/workflows/cems-deploy-azure.yml`**. If it is absent, create it using this reference. Complete the shared Azure setup first. Configure GitHub authentication in the subsection following this listing. Do **not** enable the deployment workflow against an unknown subscription or database.

```yaml
# CEMS Lesson 10: gated CI followed by OIDC deployment to Azure App Service.
# Assumes GitHub -> Azure OIDC federation scoped to main (Deployment Center).
name: CEMS Azure Deploy

on:
  push:
    branches: [main]
  workflow_dispatch:

permissions:
  contents: read

jobs:
  ci:
    uses: ./.github/workflows/cems-ci.yml
    permissions:
      contents: read

  deploy:
    name: Deploy tested Release ZIP
    needs: ci
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    timeout-minutes: 20
    permissions:
      contents: read
      id-token: write
    steps:
      - name: Download exactly the artifact produced by CI
        uses: actions/download-artifact@v4
        with:
          name: cems-release-${{ github.sha }}
          path: deploy_package

      - name: Verify Release ZIP checksum
        shell: bash
        run: |
          set -euo pipefail
          expected=$(tr -d '\r\n' < deploy_package/cems-release.sha256)
          actual=$(sha256sum deploy_package/cems-release.zip | cut -d ' ' -f 1)
          [[ "${expected,,}" == "$actual" ]]

      - name: Authenticate to Azure with OpenID Connect
        uses: azure/login@v3
        with:
          client-id: ${{ secrets.AZURE_CLIENT_ID }}
          tenant-id: ${{ secrets.AZURE_TENANT_ID }}
          subscription-id: ${{ secrets.AZURE_SUBSCRIPTION_ID }}

      - name: Deploy the tested ZIP to Windows App Service
        uses: azure/webapps-deploy@v3
        with:
          app-name: ${{ vars.AZURE_WEBAPP_NAME }}
          package: ./deploy_package/cems-release.zip

      - name: Verify live HTTPS catalog responds successfully
        shell: bash
        run: |
          set -euo pipefail
          curl --fail --show-error --silent --location \
            --retry 8 --retry-delay 10 --retry-connrefused --max-time 35 \
            "https://${{ vars.AZURE_WEBAPP_NAME }}.azurewebsites.net/Events" \
            --output /dev/null
          echo "Live deployed URL: https://${{ vars.AZURE_WEBAPP_NAME }}.azurewebsites.net" >> "$GITHUB_STEP_SUMMARY"
          echo "Deployed commit: $GITHUB_SHA" >> "$GITHUB_STEP_SUMMARY"
```

`needs: ci` tells GitHub to wait for the CI job to succeed. `download-artifact` retrieves the package produced by that run. `azure/login` obtains temporary Azure access; `webapps-deploy` uploads the ZIP. Finally, `curl` requests the live catalog as a quick **smoke test**.

The `ci` job is a **required dependency** of `deploy`. On a push to `main`, CI must succeed before the deployment job can download the **same run's, same commit's** ZIP. The deployment job requests `id-token: write` only where needed and authenticates to Azure with short-lived OpenID Connect (OIDC) credentials; there is no stored Azure client password or publish-profile secret. It deploys to Windows App Service and makes a bounded HTTPS GET to `/Events`. A successful HTTP smoke test does not replace the later authenticated, database-backed acceptance checks.

> **Federated identity binding:** This example deliberately does **not** declare a GitHub `environment:` on the deploy job. Its Azure trust must allow the **`main` branch** with the **exact OIDC subject format issued by GitHub**. Older repositories may use `repo:OWNER/REPO:ref:refs/heads/main`; repositories created, renamed, or transferred after July 15, 2026 use immutable numeric owner/repository identifiers in the `sub` claim by default (for example `repo:OWNER@123/REPO@456:ref:refs/heads/main`). The Azure federated credential must match the real issued claim. Let Deployment Center configure it where possible rather than guessing the subject. If you later add an environment such as `production`, create or update the matching Azure federated credential (an environment subject **using the repository's actual name-based or immutable-ID format**) and GitHub environment rules first; otherwise OIDC login fails with a subject mismatch. A required reviewer/environment gate is an advanced improvement, not an unannounced prerequisite of this baseline.

### Configure passwordless GitHub-to-Azure deployment in Deployment Center

OpenID Connect (OIDC) lets GitHub prove its identity to Azure and obtain a temporary access token instead of storing a permanent Azure password. A federated credential is the trust rule that tells Azure which repository and branch may request that token.

1. Ensure you own the GitHub repository, the default branch is `main`, and both workflow files are committed. GitHub repo → **Settings → Actions → General** must permit the course's approved actions and workflow execution.
2. In the Azure Web App open **Deployment Center**. Choose **Source: GitHub**, authorize the correct GitHub account, select the repository, choose branch `main`, and select **Build provider: GitHub Actions**.
3. Under **Authentication**, choose **User-assigned identity (OpenID Connect)** (recommended) rather than **Basic authentication / publish profile**. If the Azure portal permits the operation, its Deployment Center creates the required Azure user-assigned identity, federated trust, scoped Web App authorization, and GitHub configuration. **This step can require Azure role-assignment permissions; if access is denied, request the required authorization instead of switching to subscription-wide Contributor or storing an Azure client secret.**
4. Save the Deployment Center connection. Azure may generate an initial GitHub workflow that deploys **without the CEMS SQL integration tests**. Before using it for assessment, remove/disable that generated workflow after verifying the identity was configured, leaving **only the provided** `cems-ci.yml` and `cems-deploy-azure.yml` as active pipelines for this project.
5. In GitHub → repository **Settings → Secrets and variables → Actions**, verify these repository **secrets** exist (the portal may create them automatically): `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID`. These identify the OIDC user-assigned identity and Azure subscription; **no `AZURE_CLIENT_SECRET` or publish profile is used**. Do not print the values in logs or videos. In the **Variables** tab, create `AZURE_WEBAPP_NAME` with exactly the Web App resource name, not its URL.
6. Confirm the federated credential trusts exactly the intended GitHub repository and `main` branch, including **immutable repository/owner IDs** when enabled in GitHub. OIDC identity must have the permission required to **deploy to this Web App**, not subscription-wide Owner. For independently configured identities, Microsoft documents app-scoped **Website Contributor** as a typical role assignment. If `azure/login` reports a federated-credential/subject mismatch, compare repository owner/name, branch and environment subject; don't work around it with a long-lived secret.
7. Open **Actions → CEMS CI** and run it from the GitHub repository. Open a pull request and confirm the same real tests pass. After reviewing and merging to `main`, inspect **Actions → CEMS Azure Deploy**: CI runs first; only a success triggers OIDC login, ZIP deployment, and HTTPS smoke test. Verify that the artifact's source commit matches the merged commit and that the smoke test uses the Azure URL, not `localhost`.

### Verify failure gates, permissions, and evidence

1. Commit the two YAML files to a feature branch and open a pull request targeting `main`. In GitHub **Actions**, open **CEMS CI** and inspect the restore, Release build, real SQL Server test, package, and SHA-256 steps. Do not merge until they pass.
2. Confirm the GitHub repository has Actions enabled. Where available, enable a branch rule/ruleset requiring the **CEMS CI** status before merging to `main`; note that feature availability may depend on repository visibility and plan.
3. After Azure is configured, merge to `main`. GitHub runs **CEMS Azure Deploy**, calls the same CI job, and deploys only if it passed. View the **deployed commit**, workflow run, test artifact, Release ZIP hash, and HTTP smoke-test summary.
4. In a **disposable feature branch**, make a test assertion fail intentionally and open a pull request. Verify CI fails. Do not merge this deliberately defective change; restore the assertion in a follow-up commit and confirm CI passes.
5. Record the workflow URL, commit SHA, test counts, release digest, deployment run, target URL, and actual verification status in `docs/Project1-Traceability.md` and `docs/Operations-SOP.md`. Do not commit ZIPs, database files, tokens, credentials, unredacted request bodies, or participant data.

**Security boundary:** Pull-request CI must never have Azure credentials. The provided deployment workflow runs only from `main` and is the only job with OIDC token permission. The automation deploys application files only; **it does not execute `dotnet ef database update` with the web app's identity**. Migration remains a separately reviewed, explicitly authorized operation, as required by the existing release SOP.

## Implement automated infrastructure provisioning and database deployment

Infrastructure as Code describes the desired resources in a file. Bicep is Azure's declarative language; Azure CLI submits the template to Azure Resource Manager. Reapplying a template should converge on the same intended resources, rather than creating duplicates. This property is called **idempotency**. It must be tested, not assumed.

### Define the infrastructure contract

Create `infrastructure/main.bicep`. The following candidate template targets the existing resource group, Windows F1 and the Azure SQL free offer. It deliberately omits paid monitoring, private endpoints and broad SQL firewall rules. Verify API support, free-offer eligibility and the Windows runtime on the actual subscription before deployment.

```bicep
param location string = resourceGroup().location
param appName string
param sqlServerName string
param sqlAdminName string
@secure()
param sqlAdminPassword string
param databaseName string = 'cemsdb'
param windowsRuntime string

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
	name: '${appName}-plan'
	location: location
	sku: {
		name: 'F1'
		tier: 'Free'
	}
	properties: {
		reserved: false
	}
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
	name: appName
	location: location
	properties: {
		serverFarmId: plan.id
		httpsOnly: true
		siteConfig: {
			netFrameworkVersion: windowsRuntime
			minTlsVersion: '1.2'
			ftpsState: 'Disabled'
			alwaysOn: false
		}
	}
}

resource sql 'Microsoft.Sql/servers@2023-08-01' = {
	name: sqlServerName
	location: location
	properties: {
		administratorLogin: sqlAdminName
		administratorLoginPassword: sqlAdminPassword
		minimalTlsVersion: '1.2'
		publicNetworkAccess: 'Enabled'
	}
}

resource db 'Microsoft.Sql/servers/databases@2024-05-01-preview' = {
	parent: sql
	name: databaseName
	location: location
	sku: {
		name: 'GP_S_Gen5'
		tier: 'GeneralPurpose'
		capacity: 2
	}
	properties: {
		useFreeLimit: true
		freeLimitExhaustionBehavior: 'AutoPause'
		minCapacity: json('0.5')
		autoPauseDelay: 60
		maxSizeBytes: 34359738368
		requestedBackupStorageRedundancy: 'Local'
	}
}

output webAppName string = app.name
output sqlHost string = sql.properties.fullyQualifiedDomainName
output databaseNameResult string = db.name
```

Read the template in four parts: `param` declares inputs; `resource` describes an Azure resource; `properties` configures it; `output` returns useful nonsecret information. `plan.id` connects the Web App to its hosting plan, and `parent: sql` places the database under the logical server. `@secure()` marks the password as sensitive.

Do not output secrets. The API version and free-limit properties are candidate values requiring provider validation. If the provider rejects the free-offer configuration, stop; never remove the free-limit guard to make the deployment pass. Existing SQL administrator credentials must not be rotated accidentally by reapplying a template. Use a protected, consistent bootstrap secret or a separately approved identity-based design.

### Bootstrap GitHub-to-Azure trust

Create or obtain authorized federated identities in Azure. Use the same OIDC concept from the hybrid path, but a separate identity for provisioning. In Microsoft Entra ID, use App registrations (if permitted), create an application, open Certificates & secrets → Federated credentials, and add the GitHub repository/environment trust. In the resource group, open Access control (IAM) and assign only the approved provisioning role to that identity. If your institution blocks these operations, stop and record the missing permission. Bind each to the actual repository and protected GitHub environment or branch subject. Use the real issued subject, including immutable repository identifiers where applicable. Assign infrastructure permissions only at the approved resource group, and application deployment permissions only at the Web App. Creating role assignments or Entra applications may require an institutional administrator. Do not grant subscription Owner to a pipeline to bypass this restriction.

In GitHub, create a protected `infrastructure` environment with an approved reviewer where supported. Store its Azure client, tenant and subscription identifiers in the corresponding secrets and the SQL bootstrap password as `SQL_ADMIN_PASSWORD`. Store nonsecret `AZURE_RESOURCE_GROUP`, `AZURE_WEBAPP_NAME`, `AZURE_SQL_SERVER`, `SQL_ADMIN_NAME`, and `AZURE_WINDOWS_RUNTIME` as environment variables. Use the existing deployment identity separately. Never attach credentials to an AI prompt.

### Add an explicitly initiated provisioning workflow

**File: `.github/workflows/cems-provision-azure.yml`** — candidate workflow. YAML requires spaces, not tabs. Create the resource group and approve the region and cost during bootstrap. Review the plan before enabling the apply option. The protected environment is the human approval boundary; if reviewer protection is unavailable, obtain and record explicit authorization before dispatch.

```yaml
name: CEMS Infrastructure
on:
  workflow_dispatch:
    inputs:
      apply:
        description: Apply the previously reviewed infrastructure plan
        type: boolean
        default: false
permissions:
  contents: read
concurrency:
  group: cems-infrastructure
  cancel-in-progress: false
jobs:
  provision:
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    environment: infrastructure
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: actions/checkout@v7
      - uses: azure/login@v3
        with:
          client-id: ${{ secrets.AZURE_CLIENT_ID }}
          tenant-id: ${{ secrets.AZURE_TENANT_ID }}
          subscription-id: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
      - name: Validate and preview
        shell: bash
        env:
          RG: ${{ vars.AZURE_RESOURCE_GROUP }}
          APP: ${{ vars.AZURE_WEBAPP_NAME }}
          SQL: ${{ vars.AZURE_SQL_SERVER }}
          ADMIN: ${{ vars.SQL_ADMIN_NAME }}
          RUNTIME: ${{ vars.AZURE_WINDOWS_RUNTIME }}
          SQL_PASSWORD: ${{ secrets.SQL_ADMIN_PASSWORD }}
          APPLY: ${{ inputs.apply }}
        run: |
          set -euo pipefail
          : "${RG:?}" "${APP:?}" "${SQL:?}" "${ADMIN:?}" "${RUNTIME:?}" "${SQL_PASSWORD:?}"
          az group show --name "$RG" --query id -o tsv
          az bicep build --file infrastructure/main.bicep
          args=(--resource-group "$RG" --template-file infrastructure/main.bicep
            --parameters "appName=$APP" "sqlServerName=$SQL" "sqlAdminName=$ADMIN"
            "windowsRuntime=$RUNTIME" "sqlAdminPassword=$SQL_PASSWORD")
          az deployment group validate "${args[@]}" --output none
          az deployment group what-if "${args[@]}" --result-format ResourceIdOnly
          if [[ "$APPLY" == true ]]; then
            az deployment group create "${args[@]}" --mode Incremental --output none
          fi
```

In GitHub Actions, select CEMS Infrastructure → Run workflow on `main` with `apply` unchecked. Inspect the validation and what-if output. What-if previews changes without creating resources. After reviewing cost and permissions, run the same commit and parameters with `apply` checked. In the Bash listing, `set -euo pipefail` stops on errors, `args` groups command arguments, and the `if` block runs creation only when requested.

The password is supplied through a protected runner environment; do not enable shell tracing or print command arguments. For a hardened implementation, prefer protected parameter-file or Key Vault references and pinned reviewed action commit SHAs. The `what-if` result is not a cost estimate and does not guarantee successful provisioning. Review the same source commit and parameters before apply. The workflow above provisions resources only; it does not yet make the Web App operational.

### Automate configuration and schema preparation

Extend the provisioning process with reviewed scripts that perform these operations in order. Each script must check the subscription, resource group, database and permissions before making changes. If a check fails, stop. This is called failing closed.

| Operation | Required implementation and evidence |
| --- | --- |
| SQL network | Read current App Service outbound IPs and reconcile narrowly scoped rules; temporarily authorize only the migration runner's verified public IP and remove its rule in cleanup even after failure. Never enable broad Azure access. |
| SQL principals | Create a runtime-only contained user or approved managed identity; verify its permissions. Use a separate migration principal. Keep credentials in protected settings. |
| Host settings | Set Production environment and `ConnectionStrings__DefaultConnection` through protected App Service configuration. Preserve unrelated settings and verify approved time/key policies. |
| Schema | Generate reviewed idempotent EF SQL or a migration bundle from the same tested commit; apply only with the migration identity after target and recovery checks. |
| Administrator | Execute the approved production bootstrap procedure; never reuse Development credentials. |
| Release | Download the tested ZIP, verify its recorded digest, deploy, and verify the HTTPS response and expected catalog content. |

The following terminal commands generate migration artifacts from the inherited project. Use a repository-pinned compatible EF tool version; restore the tool manifest if present. Review the generated SQL before authorizing execution.

```cmd
dotnet tool restore
dotnet ef migrations script --idempotent --project .\src\CampusEvents\CampusEvents.csproj ^
	--startup-project .\src\CampusEvents\CampusEvents.csproj -o .\artifacts\cems-idempotent.sql
dotnet ef migrations bundle --project .\src\CampusEvents\CampusEvents.csproj ^
	--startup-project .\src\CampusEvents\CampusEvents.csproj --self-contained -r linux-x64 ^
	-o .\artifacts\cems-migrate
```

A migration bundle is an executable containing EF Core migrations. It lets a runner apply the reviewed schema changes without installing the full SDK. For a Linux migration runner, the reviewed bundle is executed with its protected `ConnectionStrings__DefaultConnection` environment setting and any required nonsecret configuration files. Do not pass the connection string as a visible command argument. The following is a **candidate runner step**, not a complete workflow:

```yaml
- name: Apply approved migration bundle
  shell: bash
  env:
    ConnectionStrings__DefaultConnection: ${{ secrets.CEMS_MIGRATION_CONNECTION }}
    ASPNETCORE_ENVIRONMENT: Production
  run: |
    set -euo pipefail
    : "${ConnectionStrings__DefaultConnection:?}"
    chmod +x ./migration/cems-migrate
    ./migration/cems-migrate
```

Before this step, the job must download the migration artifact from the same CI run, verify its digest, check the target and migration history, confirm backup/recovery approval and establish temporary SQL access. After it, verify schema history and remove temporary access using an always-run cleanup step. Do not use the Web App's runtime connection. If EF design-time startup requires additional configuration, supply the approved nonsecret values and test the bundle in isolation.

### Integrate the complete deployment gate

Use the inherited reusable CI workflow. Extend the pipeline so the deployment job depends on both successful CI and successful approved database preparation. Serialize releases to prevent concurrent schema changes. For the automated path, replace rather than run alongside the inherited push-triggered hybrid deploy workflow. Infrastructure provisioning can be a separately dispatched workflow; normal releases should not recreate the environment.

```text
CI → tested ZIP + migration artifact + digests
    → approved infrastructure/configuration check
    → protected migration job → schema verification
    → deploy exact tested ZIP → live verification
```

**Advanced implementation exercise (not a complete executable tutorial):** Complete the configuration, SQL principal, firewall cleanup, artifact integrity and migration orchestration scripts for the actual repository and subscription. Validate a second run without creating duplicate resources or losing records. These repository-specific scripts and the final integrated workflow are intentionally not represented as verified complete listings. Use the AI agent exercise below to develop and test the missing pieces. Work on one operation at a time: first network rules, then database users and settings, then migration execution and cleanup, and finally job dependencies. Record the result of each operation before proceeding. Until then, mark the automated path PARTIAL; use the manual or hybrid path for approved delivery if necessary.

## Implement AI agent-assisted deployment using Codex Web

An AI coding agent can inspect a repository, edit files, run supported checks and propose a pull request. It does not automatically inherit Azure Portal authentication. GitHub Actions is the execution environment for the authorized Azure operations in this browser-based path.

1. Confirm eligible Codex access and usage limits; student credit eligibility is not guaranteed. Open [Codex](https://chatgpt.com/codex) and connect the approved GitHub repository.
2. Supply Lesson 9, this lesson and the approved deployment constraints through the repository or supported task context. Do not include passwords, tokens, connection strings or participant data.
3. Bootstrap the protected GitHub environments and Azure federated identities as described above. If permissions are unavailable, record the blocker instead of granting broader access.
4. Submit the task below. Review the proposed diff, test results and workflow permissions before merging. Use GitHub Actions to run approved workflows and provide sanitized failure evidence to the agent for corrections.
5. In the pull request, open **Files changed**. Match each file to a requirement: free tiers, narrow permissions, migration separation, tests and smoke checks. Reject changes that disable tests, expose secrets or create unapproved resources.
6. Merge only reviewed changes. Open **Actions**, select the intended workflow and run the preview first. Inspect failed steps and copy only redacted error messages into a follow-up Codex task. Ask it to correct the specific failure and review the new diff before retrying.
7. Record the successful commit, workflow run, actual resource inventory and deployment URL. Retain the verified scripts in the repository for future deployments without the agent.

**Example agent task:**

```text
Deploy the existing CEMS application to the approved Azure for Students environment
through GitHub Actions. Inspect the repository and preserve its accepted architecture,
SRS contracts, tests and existing Lesson 9 CI quality gate.

Implement reproducible Bicep provisioning, protected OIDC authentication, restrictive
SQL networking, distinct runtime and migration authorities, reviewed EF migrations,
artifact integrity checks, serialized deployment and live smoke verification.

Use only approved free resource tiers. Stop for missing permissions, unavailable free
offers, destructive changes, new charges or unresolved production bootstrap/time/key
policies. Never expose credentials or disable security/tests to obtain a passing run.

Create a reviewable pull request with complete scripts, workflow files, README and SOP
changes. Identify any unexecuted checks. After human approval, use the authorized
GitHub Actions runs to provision and deploy; if you cannot dispatch or inspect a run,
state exactly which operator action or evidence is needed. Correct observed failures.

Return the deployed URL, commit SHA, workflow URLs, artifact digests, schema version,
resource inventory, actual test results, cost assumptions and remaining limitations.
```

**Checkpoint:** You can explain each generated file and permission. A generated pull request alone is not a successful deployment. Record whether the agent authored, tested, or actually observed each result. Do not claim that the agent executed a workflow if you dispatched it manually.



# Discussion

## Manual release, continuous delivery, and continuous deployment

Manual release requires an operator to execute the technical steps. Continuous delivery keeps a tested artifact ready for an approved release. Continuous deployment automatically promotes eligible changes after the configured gates pass. A manually approved automated workflow is still automation; the approval is a governance decision, not a manual file copy.

## Infrastructure as Code and reproducibility

A portal configuration may be difficult to reproduce from memory. A Bicep template records intended infrastructure in source control. Compare a second deployment with the first: unchanged resources should remain unchanged, and existing database records should survive. Review drift, which is the difference between declared and actual configuration.

## Identity, schema evolution, and recovery

OIDC exchanges a short-lived GitHub identity assertion for Azure access. It does not grant unlimited permission. SQL migrations change the database contract; deploying an older ZIP does not automatically reverse those changes. Prefer compatible schema changes, reviewed backups and a rehearsed recovery procedure. Never automatically delete data to recover from a failed release.

## Agentic engineering and accountability

An agent can accelerate implementation and troubleshooting, but a plausible script is not evidence of a working system. You remain responsible for understanding the changes, approving cost and permissions, and demonstrating the result. Compare agent-generated code with actual workflow logs and resource state.

# Verification and Validation

## Automated

1. Run the complete relational and HTTP test suite. Record the commit, runner, test count and results.
2. In a disposable feature branch, make one assertion fail. Confirm CI fails and do not merge the change. Restore the assertion and confirm CI passes.
3. Download the Release ZIP and its checksum. In the terminal, run `certutil -hashfile cems-release.zip SHA256` and compare the result with the recorded checksum.
4. For the automated path, validate Bicep and inspect what-if before applying. Repeat provisioning with the same parameters; verify that no duplicate resources appear and existing records remain.
5. Check migration history and confirm temporary firewall rules were removed. In an isolated environment, verify a failed migration blocks application deployment.
6. Open the deployment workflow summary and check the live HTTPS smoke test. Record any step you could not execute.

## Manual

### Demonstrate persistence and access boundaries on the deployed URL

Use approved, non-sensitive **disposable** test accounts and Events. Record the URL, commit SHA, successful CI/CD run URL, database schema version, and observed results. Check these in this order:

- [ ] Open `https://<app-name>.azurewebsites.net/Events` in a fresh browser or device. Verify HTTPS and visible public Published/upcoming Events; search, Category filtering, and 10/25/50 paging remain correct.
- [ ] Exercise Participant register/login, one successful Registration, and `My Registrations`. Refresh; verify the registration/remaining-capacity change persisted.
- [ ] Verify an ordinary Organizer cannot view a foreign owner's roster; verify the explicitly permitted **Organizer+Administrator** read exception and the separate Administrator-only oversight route.
- [ ] Exercise an authorized Administrator category/role operation and an eligible administrative Event cancellation, preserving the original Event owner; confirm affected rows persist across refresh.
- [ ] Produce one controlled validation/authorization/capacity refusal and verify neither confidential data nor an unauthorized database change appears.
- [ ] After an ordinary **redeploy or restart**, recheck a previously persisted Event/Registration. Do not delete the resource group or reset/seed the database to make the demo look successful.
- [ ] Inspect startup and deployment logs without exposing connection strings, password values, authentication cookies, or participant names/emails. Review error classification and Data Protection/key persistence across the normal host restart.

**Evidence:** Update `docs/Project1-Traceability.md` (`AC-008`, `AC-010`, `AC-012`, UC-001–UC-008), `docs/Operations-SOP.md`, and the assignment's GitHub/YouTube submission fields. The live application must remain accessible during the evaluation window. A local-only run is not a cloud deployment.



| Scenario | Expected result | Observed evidence |
| --- | --- | --- |
| Public catalog and Details | HTTPS; eligible Events; preserved filters and paging | Pending |
| Participant registration and cancellation | Correct eligibility, capacity and persistence | Pending |
| Organizer management and foreign ownership | Authorized mutations; foreign access refused | Pending |
| Administrator and dual-role workflows | Approved distinct role contracts | Pending |
| Rejected mutation | No unauthorized or partial write | Pending |
| Normal redeploy/restart | Persisted records remain; session policy observed | Pending |
| Runtime SQL authority | Required DML works; schema authority absent | Pending |
| Recovery rehearsal | Approved isolated restore or documented blocker | Pending |

Use fictional data. Repeat host-dependent accessibility, compatibility, performance, HTTPS, error and logging checks from Lesson 9. A public HTTP 200 alone is insufficient acceptance evidence. Do not induce faults in the live graded application without approval.

## SRS traceability matrix update with evidence

Update `docs/Project1-Traceability.md`, `docs/Production-Readiness.md`, `docs/Operations-SOP.md`, and `docs/Recovery-and-Incident-Response.md`. Preserve original dated evidence. Record the deployment path, source commit, workflow URLs, artifact SHA-256, host URL, schema history, actual resource inventory, approved cost and observed outcomes. Use the inherited statuses; mark AC-012 VERIFIED only after the approved deployed workflows have actually been demonstrated. Record unresolved controls separately.

## Rehearse the midterm demonstration and architectural defense

Demonstrate the live catalog and protected workflows, explain the request-to-database path, identify the tested release, show the selected deployment procedure, and explain one failure and its correction. Compare the four approaches and identify which were executed. Submit the assignment-required repository and demonstration links. Keep the live URL available during grading.

# Exercises

## Exercise: compare deployment approaches

Create a four-row table showing who provisions, migrates, deploys and verifies each path. Include one advantage and one limitation per row. Explain why typing an Azure CLI command is not the same as a pipeline executing it automatically.

## Exercise: diagnose a blocked release

Use a disposable branch to fail one test. Capture the failed job and explain why deployment cannot start. Restore the test and capture the passing run. For a migration failure, identify the equivalent job dependency without damaging the live database.

## Exercise: review an AI-generated infrastructure change

Review a Bicep or workflow diff from Codex or your own branch. Annotate three lines that control cost, permissions or secrets. Propose a correction for any unsafe setting and describe how to verify it without creating paid resources.

## Exercise: rehearse recovery

Write a recovery checklist identifying the previous ZIP, its checksum, database schema compatibility and backup. Rehearse in an authorized isolated environment if available; otherwise label the rehearsal unexecuted. Explain why replacing the ZIP does not undo database migrations.

# Troubleshooting Common Problems

## Azure hosting problems

| Symptom | Likely cause / safe next step |
| --- | --- |
| Azure for Students registration rejected | Verify full student eligibility, institutional email, account/tenant, and prior student-offer use; use Microsoft's education support or authorized fallback. |
| Only Azure for Students **Starter** shown | Stop: Starter is a different subscription and is excluded from the Azure SQL free offer. |
| Free SQL option missing or final summary shows a charge | Wrong subscription, offer quota, region/plan, or selection. Do **not** continue without a no-charge or explicitly approved credit-backed plan. |
| Web App pricing jumps to B1/S1/P1 | Return to **Windows Free F1**; confirm region availability. Free F1 lacks production scaling/always-on guarantees. |
| GitHub deployment generated a second workflow | Disable/remove the auto-generated workflow after confirming its OIDC identity setup; use the course CI → CD dependency only. |
| `azure/login` OIDC fails | Missing GitHub secrets, wrong subscription/tenant/client IDs, incorrect `main` branch federated subject (**including the newer immutable-ID claim format**), or missing app-scoped role assignment. |
| CI fails to connect to SQL Server | Windows LocalDB unavailable/not started or fixture misconfigured; keep relational tests enabled and do not point them at Azure production SQL. |
| App shows HTTP 500 after successful ZIP deploy | SQL firewall, wrong `ConnectionStrings__DefaultConnection`, schema not migrated, app settings, unsupported runtime, or safe error handling. Inspect redacted logs and target. |
| Azure SQL login/connect fails | Check selected networks and **all current Web App outbound IPs**, SQL contained-user credentials/roles, TLS and DB name. Do not open the server broadly. |
| Database free usage exhausted | Auto-pause until next month is expected; report the blocker and use an approved accommodation, not billed overages. |
| Login lost on redeploy or host restart | Review App Service persistent Data Protection keys, cookie/session configuration, and whether hosting changed instance/slot; keep secrets/keys out of Git. |
| Database tables disappear after deployment | Stop; inspect target database and migration process. `EnsureDeleted`, reset scripts, or unconditional startup migrations must not be used on persisted production data. |



| Symptom | Likely cause / safe next step |
| --- | --- |
| Agent cannot deploy | Verify repository access and workflow permissions; use authorized operator dispatch. |
| Bicep validation fails | Inspect API versions, runtime values and provider constraints; retain cost guards. |
| OIDC subject mismatch | Compare the actual issued branch/environment subject and Azure trust. |
| SQL migration fails | Check target, identity, firewall and migration history; block application promotion. |
| Repeated provisioning changes resources | Inspect drift and parameter changes; do not rotate credentials or recreate SQL accidentally. |
| Successful deployment but HTTP 500 | Inspect protected logs, configuration, schema and network. |
| Free offer unavailable | Stop and request an approved accommodation. |

# Checking Your Understanding

1. What is the difference between publication and deployment?
2. Why must CI use a disposable database rather than the deployed CEMS database?
3. What does Bicep describe, and what does Azure CLI execute?
4. Why are runtime, migration and deployment identities separate?
5. What does OIDC protect against, and what does it not authorize automatically?
6. Why does a successful public smoke test not establish AC-012 by itself?
7. How can an AI agent help build a pipeline that later runs without the agent?
8. What evidence demonstrates that a second deployment preserves data?

# Summary

CEMS delivery connects a verified source revision to an approved live environment. Manual deployment exposes the individual operations; hybrid deployment automates application promotion; IaC and migration automation extend repeatability; an AI agent can assist in implementing and correcting these processes. All paths retain the same security, persistence and acceptance obligations.

# Checkpoint

## Record the release and plan cleanup after grading

Do not confuse the **Azure SQL database administrator**, the **SQL migration operator**, the limited **SQL runtime user**, the **CEMS Administrator role**, and the **GitHub OIDC deployment identity**; those are different authority boundaries. Maintain the Lesson 09 privilege matrix even if the same student operates several identities in a learning exercise.

Only after all selected deployment paths are complete and you have confirmation that evaluation and artifact retention are complete, delete the **single CEMS resource group** using the portal. This removes its managed Web App, plan, SQL server, and database; verify there are no additional billed resources elsewhere, retain the nonsecret workflow and evidence records, and remove unused GitHub OIDC credentials and Azure app-authorizations as appropriate. **Deleting a resource group irreversibly destroys its hosted database unless an approved backup/recovery procedure has been completed.** Do not delete while the live URL is still required for evaluation.



Before committing, confirm the selected deployment path, actual test evidence, protected configuration, schema history, live acceptance results, documentation and grading availability. Record any blocked or unverified operation instead of claiming completion.

```cmd
git status --short
git add .
git diff --cached --stat
```

Inspect staged files for credentials, generated ZIPs, database files and sensitive evidence. Only after the applicable checks pass:

```cmd
git commit -m "Lesson 10: Implemented and Verified"
```

If acceptance remains incomplete, use a commit message that accurately describes the partial state. After grading and explicit approval, follow the inherited resource cleanup procedure; retain approved evidence and backups before deletion.

# Next Lesson Preview

Project 1 concludes with the midterm delivery and architectural defense. Continue with the next assigned project or course unit; no new CEMS functional requirements are introduced here.

# Appendix

## Deployment artifact inventory

| Artifact | Purpose | Evidence to retain |
| --- | --- | --- |
| `.github/workflows/cems-ci.yml` | Reusable quality gate | Run URL and test results |
| `.github/workflows/cems-deploy-azure.yml` | Application promotion | Run URL and deployed commit |
| `.github/workflows/cems-provision-azure.yml` | Candidate infrastructure workflow | Validation, plan and apply evidence |
| `infrastructure/main.bicep` | Candidate desired resources | Reviewed commit and actual inventory |
| Configuration and SQL scripts | Repository-specific automation | Redacted execution and permission checks |
| Migration artifact | Reviewed schema change | Digest and migration history |
| Release ZIP | Tested application | SHA-256 and source commit |
| Operational records | Decisions and recovery | Owners, status and dates |

## References and implementation status

**Primary references inherited from Lesson 09 (not independently rechecked for this lesson):**

- [Azure for Students eligibility, $100 credit, and verification](https://learn.microsoft.com/en-us/azure/education-hub/about-azure-for-students)
- [ASP.NET Core on App Service: Windows hosting and Free F1](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore)
- [Azure SQL Database free-tier creation and CLI safety switches](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier?view=azuresql-db)
- [Azure SQL free-tier FAQ, student-offer exclusion, and exhaustion behavior](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier-faq?view=azuresql-db)
- [App Service Deployment Center, GitHub Actions, and OIDC](https://learn.microsoft.com/en-us/azure/app-service/deploy-continuous-deployment)
- [Azure App Service deployment authentication using OIDC](https://learn.microsoft.com/en-us/azure/app-service/deploy-github-actions)
- [Azure Login v3: immutable OIDC subject claims and migration](https://github.com/Azure/login#immutable-subject-claims)
- [Configure Azure App Service environment variables and connection strings](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
- [Azure SQL firewall and public network access](https://learn.microsoft.com/en-us/azure/azure-sql/database/firewall-configure)
- [GitHub workflow syntax and permission controls](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Azure App Service Data Protection key-ring behavior](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/default-settings?view=aspnetcore-10.0)



- [Bicep overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [Azure CLI installation](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli)
- [Azure deployment what-if](https://learn.microsoft.com/en-us/azure/azure-resource-manager/templates/deploy-what-if)
- [EF Core applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [GitHub Actions OIDC with Azure](https://docs.github.com/en/actions/security-for-github-actions/security-hardening-your-deployments/configuring-openid-connect-in-azure)
- [Codex documentation](https://developers.openai.com/codex/)

Use these references when portal labels or service options differ. Check current availability before creating resources. The new Bicep, provisioning workflow and migration step are candidate listings, not deployment-verified artifacts. Complete and validate the repository-specific automation, production Administrator bootstrap, runtime compatibility, free-tier eligibility and authorization before claiming the fully automated path works.
