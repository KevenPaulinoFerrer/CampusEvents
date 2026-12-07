# CEMS deployment operations SOP

This procedure promotes only a tested Release artifact to an approved CEMS environment.

## Required roles

| Role | Responsibility |
| --- | --- |
| Change approver | Approves scope, target, window, and rollback decision |
| Deployment operator | Builds and promotes the approved artifact |
| Migration operator/DBA | Reviews and applies migrations with a separate migration authority |
| Application operator | Checks startup, health, configuration, and smoke workflows |
| Recovery owner | Controls backup/restore evidence and escalation |

## 1. Approve

Record:

- change owner and reviewer;
- target environment;
- source commit;
- Release artifact SHA-256;
- deployment window;
- rollback trigger and recovery owner.

Do not promote an uncommitted or untested revision.

## 2. Preflight

From a clean checkout, run:

```powershell
dotnet restore CampusEvents.slnx
dotnet build CampusEvents.slnx -c Release --no-restore
dotnet test CampusEvents.slnx -c Release --no-build
```

Confirm:

- the application and migration principal are separate identities;
- `ASPNETCORE_ENVIRONMENT=Production`;
- `ConnectionStrings__DefaultConnection` is host-provided;
- migrations match the target database;
- a recovery point and backup decision exist;
- no Development seed credentials are deployed.

## 3. Change

1. Produce the artifact:

```powershell
dotnet publish src/CampusEvents/CampusEvents.csproj -c Release --no-build -o artifacts/CampusEvents-Release
tar -a -cf artifacts/campus-events-release.zip -C artifacts/CampusEvents-Release .
certutil -hashfile artifacts/campus-events-release.zip SHA256
```

2. Record the commit and artifact digest.
3. With the separately authorized migration principal, review and apply the migration script or EF migration bundle.
4. Promote the same artifact verified by CI.

Never use the application runtime credential for schema migration.

## 4. Verify

After deployment, verify:

- HTTPS startup and catalog availability;
- schema migration history;
- login/logout and protected-route behavior;
- Participant registration/cancellation;
- Organizer-owned Event management;
- Administrator role, Event, and Category workflows;
- database persistence after refresh;
- no exception, SQL, cookie, password, or participant-detail disclosure.

Record startup status, schema version, smoke results, and correlation IDs.

## 5. Respond

If startup or smoke verification fails:

1. Preserve sanitized logs and the correlation ID.
2. Stop or prevent further promotion.
3. Confirm artifact and migration state.
4. Redeploy the prior tested artifact only if schema compatibility is preserved.
5. Escalate database recovery if migration or data restoration is required.
6. Do not run a destructive migration rollback without DBA approval.

The release binary rollback restores application code; it does not restore removed database rows.

## Related records

- [Project1-Traceability.md](Project1-Traceability.md)
- [Production-Readiness.md](Production-Readiness.md)
- [Recovery-and-Incident-Response.md](Recovery-and-Incident-Response.md)
