# CEMS recovery and incident response

This document is a deployment tabletop/runbook, not an authorization to access production data.

## Recovery objectives

RPO and RTO have not been institutionally approved in this repository.

| Decision | Current state | Owner |
| --- | --- | --- |
| RPO | BLOCKED-POLICY-UNDECIDED | Institution data/privacy owner and DBA |
| RTO | BLOCKED-POLICY-UNDECIDED | Service owner and host operator |
| Restore target | BLOCKED-HOST-NOT-SPECIFIED | DBA/backup operator |

Until approved, use non-production rehearsal only.

## HTTP 500 or startup failure

1. Stop repeated deploy attempts.
2. Verify the running commit/artifact from release evidence.
3. Check sanitized application/startup logs and trace/correlation IDs.
4. Verify `ASPNETCORE_ENVIRONMENT=Production`.
5. Verify the host can reach the approved SQL target.
6. Verify the runtime identity can read/write required EF Core tables.
7. Compare current migrations with `__EFMigrationsHistory`.
8. Escalate to the DBA for migration mismatch or unavailable SQL.

Do not display exception details, SQL text, connection strings, or server paths to users.

## Lost SQL connection

1. Confirm the application is receiving a database configuration, without printing it.
2. Check SQL firewall rules and approved network routes.
3. Check runtime credential validity and expiration.
4. Confirm TLS and connection timeout policy.
5. Verify only the application principal is being used.
6. Escalate persistent access failure to the DBA.

## Migration mismatch

1. Compare the deployed commit with migration history.
2. Stop automatic application startup migrations.
3. Preserve the migration log and target identity.
4. Obtain DBA/deployment review for any forward or rollback migration.
5. Do not substitute the runtime principal for the migration principal.

## Isolated restore procedure

Only an authorized DBA/backup operator may perform this procedure.

1. Confirm target and recovery point.
2. Identify a separate restore database.
3. Create or receive an authorized backup.
4. Restore to the separate database.
5. Verify restored:
   - `__EFMigrationsHistory`;
   - Events and Categories;
   - Registrations;
   - Identity accounts and role memberships;
   - referential and capacity invariants.
6. Compare representative record counts and timestamps with the chosen recovery point.
7. Record evidence without copying names, emails, passwords, or credentials.
8. Promote only after operator and DBA approval.

Restored participant data is sensitive and must retain its approved access and retention controls.

## Compromised Administrator incident

Scenario: an Administrator unexpectedly grants itself Organizer membership and opens a foreign Event roster.

### Detection

- Review security events for `OrganizerGrant`, target user ID, actor ID, outcome, and trace ID.
- Review HTTP authorization failures and roster access.
- Do not include participant roster data in the incident summary.

### Containment

1. Disable or suspend the affected account with the Identity authority.
2. Revoke Organizer membership.
3. Revoke active application sessions.
4. Preserve bounded security-event evidence and trace IDs.
5. Restrict access to the log, database, backup, and key stores.

### Investigation

- Identify who approved the role authority.
- Check role grants/removals and foreign-roster requests.
- Determine whether sessions or credentials were also compromised.
- Separate SQL Server administration, CEMS Identity administration, and application runtime authority.

### Credential and key response

If runtime SQL credentials, migration credentials, or Data Protection keys may be exposed:

1. Escalate to the credential/key custodian.
2. Revoke or rotate the affected secret/key.
3. Verify authentication cookie/key-ring behavior after recovery.
4. Record the action without copying secret values.

### Recovery

1. Restore least-privilege role membership.
2. Require renewed authentication for affected users.
3. Verify owner, foreign, dual-role, and Participant route boundaries.
4. Confirm no unauthorized roster export or role change remains.
5. Escalate participant disclosure to the data/privacy owner.

### Post-incident review

Record:

- detection time;
- containment owner;
- evidence location;
- affected systems;
- affected roles/accounts;
- notification decision from policy;
- retention and deletion decision;
- corrective controls and follow-up date.

## Tabletop rehearsal record

Current state: not rehearsed.

Required evidence:

- participant/observer/operator names or roles;
- isolated environment identity;
- chosen recovery point;
- scenario start/end times;
- first diagnostic performed;
- restore or rollback outcome;
- successful post-recovery checks;
- unresolved RPO/RTO decision.
