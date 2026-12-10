# CEMS production-readiness register

| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Account endpoints and HTTP tests | Fixed-window 5-request-per-minute policy by route and remote IP is implemented; integration suite does not yet exercise 429 behavior | NOT VERIFIED | Execute isolated HTTP tests that submit valid anti-forgery tokens and verify 429/replenishment |
| OPS-HTTP-LOG | Application/host operator | HTTP logging middleware and restricted diagnostic sink | Request method, path, status, and duration are allowlisted; bodies, headers, cookies, and query strings are excluded; no restricted sink capture has been run | NOT VERIFIED | Capture normal, 429, and 500 entries with a test sink |
| OPS-SQL | Deployment operator / DBA | Runtime and migration identities | SQL identity, firewall, and migration authority remain to be provisioned | BLOCKED—HOST NOT SPECIFIED | Confirm runtime and migration principal separation |
| OPS-AZURE-CD | Deployment operator | GitHub OIDC and App Service | CI/CD workflow exists but Azure identities and live resource evidence are not yet configured | BLOCKED—HOST NOT SPECIFIED | Create protected environments and OIDC identities; run reviewed deploy |
| OPS-IAC | Infrastructure approver | Bicep and provisioning workflow | Candidate F1/free-SQL template and protected what-if/apply workflow exist; provider and subscription approval remain unexecuted | NOT VERIFIED | Validate and what-if in the approved subscription before apply |
| OPS-RECOVERY | Backup operator | SQL backup and restore procedure | Restore target and recovery owner are pending | BLOCKED—HOST NOT SPECIFIED | Rehearse isolated restore in the approved environment |
| OPS-TIME | Application maintainer | Application TimeProvider and configured schedule | System clock injection is registered; institution zone/DST policy is pending | BLOCKED-POLICY-UNDECIDED | Obtain approved zone and DST policy |
| OPS-CONFIG | Deployment operator | Development and host configuration | LocalDB setting exists only in Development; production host settings and key ring remain unspecified | BLOCKED-HOST-NOT-SPECIFIED | Define host owners, TLS, proxy, cookie, key-ring, and secret custody |
| OPS-INCIDENT | Security/operations owner | [Recovery-and-Incident-Response.md](Recovery-and-Incident-Response.md) | Incident playbook prepared; institutional notification and escalation contacts remain pending | NOT VERIFIED | Assign security owner and approved contacts |
| OPS-RPO-RTO | DBA/data owner | Restore and recovery rehearsal | RPO/RTO are not institutionally approved | BLOCKED-POLICY-UNDECIDED | Name RPO/RTO owner and rehearse restore |

## Authority separation

| Authority | CEMS responsibility | Privileges outside CEMS |
| --- | --- | --- |
| Application runtime SQL principal | Normal EF Core and Identity operations | Server administration, migrations, unrestricted `db_owner`, or `sa` |
| Migration principal | Apply reviewed migrations | Everyday HTTP request processing |
| SQL Server/DBA | Database provisioning, firewall, backups, restore | Automatic application runtime use |
| Identity/security authority | Privileged role governance | SQL instance or DBA authority |
| Data/privacy owner | Participant access, disclosure, retention, and incident decisions | Knowledge of database credentials |

## Configuration and session custody

| Asset | Development source | Production owner/source | Decision |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | LocalDB or approved local protected configuration | Host secret store or approved managed identity | Pending least-privilege runtime principal |
| `SeedAccounts:*` | Development user secrets | No production credential | Development seeding remains environment-gated |
| `ASPNETCORE_ENVIRONMENT` | Development launch profile | Host setting | Must be `Production` |
| Application time zone | Local UTC-04 fixed test convention | Institution policy owner | Policy not approved |
| Identity cookie | ASP.NET Core Identity/Data Protection | Host security owner | HTTPS-only, HttpOnly, lifetime, renewal, and key ring pending |
| Data Protection key ring | Local developer profile | Persistent protected storage/custodian | Survives restart and is never public |
| SQL network/TLS | Local development | Infrastructure/DBA owner | Restrict firewall and require TLS |

## Sensitive-data handling

- Account and participant identifiers are restricted to their authorized workflows.
- HTTP logging excludes bodies, headers, cookies, query strings, passwords, and connection details.
- Privileged role changes record action, resolved actor ID, target ID, outcome, and trace ID only.

## Participant-data inventory

| Data or association | Purpose | Ordinary authorized audience | Policy decision |
| --- | --- | --- | --- |
| `ApplicationUser.DisplayName` and `Email` | Account identity and permitted registration rosters | Account holder, roster-authorized Organizer, relevant Administrator workflow | Retention/disclosure owner pending |
| Identity role membership/login state | Authorization and account governance | Server components and authorized role administrators | Audit access and retention owner pending |
| `Event.OrganizerId` | Ownership and foreign-Event access decisions | Server authorization and management views | Owner identifiers must stay out of debug exports |
| `Registration` user/Event/timestamp | Current registration and capacity | Participant for own rows; roster-authorized Organizer | Post-Event retention policy pending |
| Administrator role-management actions | Privilege assignment and revocation | Authorized Administrators and incident reviewers | Tamper-resistant review and retention policy pending |
| SQL backups, logs, exports, and evidence | Recovery and operations | Named operators/reviewers | Encryption, deletion, and evidence retention owner pending |

## Readiness decision

| Control | Responsible owner | Evidence/location | Decision |
| --- | --- | --- | --- |
| HTTP/account abuse | Application maintainer | [Program.cs](/D:/fullstack/CampusEvents/src/CampusEvents/Program.cs), pending HTTP tests | Implementation present; policy evidence pending |
| Application and SQL privileges | Deployment operator/DBA | This register | Separate principals required |
| Authentication sessions/key ring | Host security owner | Host configuration pending | Not verified |
| Participant information | Data/privacy owner | Data inventory above | Retention/disclosure policy pending |
| Database recovery | DBA/backup operator | [Recovery-and-Incident-Response.md](Recovery-and-Incident-Response.md) | Restore rehearsal and RPO/RTO pending |
| Incident response | Security/operations owner | [Recovery-and-Incident-Response.md](Recovery-and-Incident-Response.md) | Institutional contacts pending |
