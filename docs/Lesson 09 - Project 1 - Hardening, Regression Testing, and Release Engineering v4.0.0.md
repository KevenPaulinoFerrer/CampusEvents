# **Project: Campus Events**
## **Lesson 9 — Hardening, Regression Testing, and Release Engineering**

Revision: 2026.11.29.4 (document version 4.0.0)

# Table of Contents

- [Review of Last Lesson](#review-of-last-lesson)
- [Learning Objectives](#learning-objectives)
- [SRS Requirements and Use Cases](#srs-requirements-and-use-cases)
	- [SRS acceptance and operational readiness](#srs-acceptance-and-operational-readiness)
- [Feature Preview](#feature-preview)
- [Design and Coding](#design-and-coding)
	- [Inspect the inherited solution](#inspect-the-inherited-solution)
	- [Initialize the final traceability working record](#initialize-the-final-traceability-working-record)
	- [Harden the inherited unexpected-error response](#harden-the-inherited-unexpected-error-response)
	- [Apply bounded abuse prevention and review account security](#apply-bounded-abuse-prevention-and-review-account-security)
	- [Configure production-safe HTTP request logging](#configure-production-safe-http-request-logging)
	- [Review authorization, anti-forgery, and secret boundaries](#review-authorization-anti-forgery-and-secret-boundaries)
	- [Define production configuration, database principals, and session-key custody](#define-production-configuration-database-principals-and-session-key-custody)
	- [Review the catalog, scope-specific queries, and page state](#review-the-catalog-scope-specific-queries-and-page-state)
	- [Review static asset delivery for production](#review-static-asset-delivery-for-production)
	- [Audit dependencies and release inputs](#audit-dependencies-and-release-inputs)
	- [Coordinate Event lifecycle mutations](#coordinate-event-lifecycle-mutations)
	- [Coordinate participant cancellation with Event edits](#coordinate-participant-cancellation-with-event-edits)
	- [Establish a consistent application-time policy](#establish-a-consistent-application-time-policy)
	- [Classify data exposure and record bounded security events](#classify-data-exposure-and-record-bounded-security-events)
	- [Plan recovery and operational response](#plan-recovery-and-operational-response)
	- [Finalize the inherited README and repository handoff](#finalize-the-inherited-readme-and-repository-handoff)
	- [Prepare a Release artifact and an approved deployment handoff](#prepare-a-release-artifact-and-an-approved-deployment-handoff)
	- [Implement GitHub Actions CI](#implement-github-actions-ci)
		- [Check the repository and run the baseline locally](#check-the-repository-and-run-the-baseline-locally)
		- [Add the reusable GitHub Actions CI workflow](#add-the-reusable-github-actions-ci-workflow)
		- [Verify the CI failure gate and release evidence](#verify-the-ci-failure-gate-and-release-evidence)
- [Discussion](#discussion)
	- [Requirements-driven stabilization and bounded change](#requirements-driven-stabilization-and-bounded-change)
	- [Requirements traceability and reproducible evidence](#requirements-traceability-and-reproducible-evidence)
	- [Failure classification, authorization, and defense in depth](#failure-classification-authorization-and-defense-in-depth)
		- [Independent roles are not independent security authorities](#independent-roles-are-not-independent-security-authorities)
	- [Abuse prevention, account policies, and application availability](#abuse-prevention-account-policies-and-application-availability)
	- [Application, deployment, database, and identity authorities](#application-deployment-database-and-identity-authorities)
	- [Usability, accessibility, and compatibility as system qualities](#usability-accessibility-and-compatibility-as-system-qualities)
	- [Query efficiency, deterministic retrieval, and performance evidence](#query-efficiency-deterministic-retrieval-and-performance-evidence)
	- [Static asset delivery and performance trade-offs](#static-asset-delivery-and-performance-trade-offs)
	- [Regression testing and confidence across verification boundaries](#regression-testing-and-confidence-across-verification-boundaries)
	- [Secrets, cookies, Data Protection, and host trust](#secrets-cookies-data-protection-and-host-trust)
	- [Release engineering, configuration, and deployment correctness](#release-engineering-configuration-and-deployment-correctness)
	- [Sensitive-data lifecycle and accountable security events](#sensitive-data-lifecycle-and-accountable-security-events)
	- [Recovery, operational procedures, and incident decision-making](#recovery-operational-procedures-and-incident-decision-making)
	- [Dependency stewardship and secure release provenance](#dependency-stewardship-and-secure-release-provenance)
	- [End-to-end architectural reasoning and technical defense](#end-to-end-architectural-reasoning-and-technical-defense)
- [Verification and Validation](#verification-and-validation)
	- [Automated](#automated)
		- [Establish the test environment and discover the actual suite](#establish-the-test-environment-and-discover-the-actual-suite)
		- [Retain the controlled last-seat evidence boundary](#retain-the-controlled-last-seat-evidence-boundary)
		- [Verify controlled cross-workflow interleavings](#verify-controlled-cross-workflow-interleavings)
		- [Verify account-request limits and authentication behavior](#verify-account-request-limits-and-authentication-behavior)
		- [Verify production-safe HTTP request diagnostics](#verify-production-safe-http-request-diagnostics)
		- [Verify safe security-event and information boundaries](#verify-safe-security-event-and-information-boundaries)
		- [Record dependency and release-input evidence](#record-dependency-and-release-input-evidence)
	- [Manual](#manual)
		- [Local hardening and regression](#local-hardening-and-regression)
		- [Accessibility, compatibility, and performance](#accessibility-compatibility-and-performance)
		- [Deployment and persistence handoff](#deployment-and-persistence-handoff)
		- [Production security and operational readiness review](#production-security-and-operational-readiness-review)
		- [Verify the production-safe unexpected-error boundary](#verify-the-production-safe-unexpected-error-boundary)
		- [Review usability, accessibility, and browser compatibility](#review-usability-accessibility-and-browser-compatibility)
		- [Measure the performance contract in its specified context](#measure-the-performance-contract-in-its-specified-context)
		- [Verify the Release handoff](#verify-the-release-handoff)
	- [SRS traceability matrix update with evidence](#srs-traceability-matrix-update-with-evidence)
		- [Operational control and release-decision record](#operational-control-and-release-decision-record)
- [Exercises](#exercises)
	- [Exercise: diagnose and repair an authorization regression](#exercise-diagnose-and-repair-an-authorization-regression)
	- [Exercise: choose a fair account-request budget](#exercise-choose-a-fair-account-request-budget)
	- [Exercise: trace excessive database privileges](#exercise-trace-excessive-database-privileges)
	- [Exercise: preserve useful security evidence without exposing a roster](#exercise-preserve-useful-security-evidence-without-exposing-a-roster)
	- [Exercise: respond to a compromised Administrator account](#exercise-respond-to-a-compromised-administrator-account)
	- [Optional extension: compare recovery architectures](#optional-extension-compare-recovery-architectures)
- [Troubleshooting Common Problems](#troubleshooting-common-problems)
- [Checking Your Understanding](#checking-your-understanding)
- [Summary](#summary)
- [Checkpoint](#checkpoint)
- [Next Lesson Preview](#next-lesson-preview)
- [Appendix](#appendix)
	- [Release strategies and delivery automation](#release-strategies-and-delivery-automation)
		- [Manual release, continuous delivery, and continuous deployment](#manual-release-continuous-delivery-and-continuous-deployment)
		- [Immutable artifacts, rollout patterns, and rollback](#immutable-artifacts-rollout-patterns-and-rollback)
	- [Production schema evolution and data recovery](#production-schema-evolution-and-data-recovery)
		- [Reviewable migrations and environment identity](#reviewable-migrations-and-environment-identity)
		- [Expand/contract changes and compatible rollouts](#expandcontract-changes-and-compatible-rollouts)
	- [Production observability and advanced performance diagnosis](#production-observability-and-advanced-performance-diagnosis)
		- [Logs, metrics, traces, and correlation](#logs-metrics-traces-and-correlation)
		- [Latency distributions, query plans, and conditional optimization](#latency-distributions-query-plans-and-conditional-optimization)
		- [Static asset delivery, caching, and compression](#static-asset-delivery-caching-and-compression)
	- [Threat modeling, abuse prevention, and distributed defenses](#threat-modeling-abuse-prevention-and-distributed-defenses)
		- [Map CEMS trust boundaries and attack paths](#map-cems-trust-boundaries-and-attack-paths)
		- [Compare local, distributed and perimeter request limits](#compare-local-distributed-and-perimeter-request-limits)
	- [Production identity, session protection, and privilege governance](#production-identity-session-protection-and-privilege-governance)
		- [Account lifecycle, MFA and recovery decisions](#account-lifecycle-mfa-and-recovery-decisions)
		- [Data Protection key-ring persistence and cookie lifecycle](#data-protection-key-ring-persistence-and-cookie-lifecycle)
		- [Browser response headers and reverse-proxy trust](#browser-response-headers-and-reverse-proxy-trust)
	- [SQL Server privilege separation, infrastructure and secret custody](#sql-server-privilege-separation-infrastructure-and-secret-custody)
		- [Design a permission boundary for application and migrations](#design-a-permission-boundary-for-application-and-migrations)
		- [Protect the database network, secrets and backup keys](#protect-the-database-network-secrets-and-backup-keys)
	- [Data lifecycle, incident response, and operational procedures](#data-lifecycle-incident-response-and-operational-procedures)
		- [Manage retention, exports, logs and reviews](#manage-retention-exports-logs-and-reviews)
		- [Run a controlled security incident tabletop](#run-a-controlled-security-incident-tabletop)
	- [Supply-chain assurance and release integrity](#supply-chain-assurance-and-release-integrity)
		- [Build a dependency inventory and patch policy](#build-a-dependency-inventory-and-patch-policy)
		- [Establish artifact provenance and promotion controls](#establish-artifact-provenance-and-promotion-controls)
	- [Recovery architecture, service objectives, and scaling](#recovery-architecture-service-objectives-and-scaling)
		- [Choose recovery capabilities and service targets](#choose-recovery-capabilities-and-service-targets)
		- [Scale requests without weakening shared invariants](#scale-requests-without-weakening-shared-invariants)

# Review of Last Lesson

In Lesson 8, you extended CEMS with Administrator features. You enforced authorization across roles and individual resources, displayed current registrations without exposing unrelated participant data, protected Category deletion with database constraints, and treated role changes as changes to authorization. Your checkpoint includes the Organizer registration list (including the explicit Organizer-plus-Administrator exception), application-wide Event oversight and cancellation, Organizer role assignment, and case-insensitive Category management.

The accepted solution uses ASP.NET Core MVC/Razor, EF Core with SQL Server, Identity, an injectable `TimeProvider`, and relational and authenticated-HTTP regression tests. Earlier lessons established public search and 10/25/50 pagination, Participant registration with transactional capacity enforcement, and protected Event lifecycle actions. You will stabilize this application, prepare its safe error response and repository handoff, evaluate system qualities, and carry the accepted workflows into the approved release process.

The application now has an additional responsibility: serving CEMS on a real host means protecting its public account forms, database credentials, authentication sessions, participant information and recovery path. Trace a failed login, a released Event update and a suspected privileged-account misuse through their request, persistence and operational boundaries as you prepare the final handoff.

# Learning Objectives

By the end of this lesson, you should be able to:

1. **Evaluate** CEMS against its Software Requirements Specification (SRS) and correct identified problems without unnecessarily redesigning working features.
2. **Construct** a trace from each requirement to the code that implements it and the observed test results that demonstrate it.
3. **Analyze** security and failure-handling boundaries, distinguishing expected refusals from unexpected faults and preserving protected data.
4. **Evaluate** usability, accessibility, compatibility, and data-retrieval behavior using both static inspection and observable user interaction.
5. **Design and interpret** a regression strategy across component, relational, HTTP, concurrency, and manual verification boundaries.
6. **Distinguish** build, publication, deployment, configuration, schema migration, and live operational verification, and explain their risks.
7. **Assess** performance and reliability claims in the context of data volume, test conditions, database persistence, and environment fidelity.
8. **Defend** end-to-end architectural decisions using constraints, control/data flow, explicit trade-offs, and reproducible evidence.
9. **Configure and verify** bounded abuse prevention for account forms, interpret HTTP 429, and compare Identity lockout with request throttling.
10. **Distinguish and document** application runtime, migration, SQL Server administration, privileged identity governance and data-ownership authorities; review session-key and secret custody.
11. **Classify and protect** CEMS participant and account information across views, logs, backups and evidence while designing useful bounded security-event metadata.
12. **Evaluate** NuGet dependency advisories, release inputs and artifact provenance, and justify patch or exception decisions.
13. **Prepare and rehearse** a deployment SOP, outage/recovery runbook and privileged-account incident playbook, using recovery and readiness criteria suitable for the selected host.
14. **Configure and verify** metadata-only ASP.NET Core HTTP request/response logging, including safe status/duration evidence and sensitive-data exclusions.
15. **Implement and interpret** GitHub Actions CI with real SQL Server relational tests, a reproducible Release artifact, and an enforced failure gate.

# SRS Requirements and Use Cases

CEMS now contains its required application features. In this lesson, you will verify that they work together correctly, improve security and reliability, and prepare the application for release. Use the approved Project 1 SRS v1.4.0 (including CR-005).

| SRS reference | Required behavior / constraint | Lesson contribution |
| --- | --- | --- |
| `UC-001`–`UC-008`; `AC-001`–`AC-007` | All four actors complete the specified public, registration, organizer, and administrator workflows with the approved business rules. | Regress the accepted implementation, including filtered pagination, ownership, capacity, role changes, Category constraints, and controlled failures. |
| `BR-AUT-001`–`BR-AUT-004`; `NFR-SEC-001` | Protected operations enforce effective server authorization independently of navigation visibility. | Audit direct routes, role decisions, ownership filters, and dual-role behavior with positive and negative cases. |
| `NFR-SEC-002`–`NFR-SEC-004` | Protect password verification, state-changing forms, and secret configuration. | Inspect Identity usage, anti-forgery on POST requests, Development secrets, and publication inputs. |
| `NFR-SEC-005`; SRS §11; `AC-009` | Unexpected faults show a generic response; expected validation, login, authorization, missing-resource, and business refusals receive appropriate feedback. | Inspect and, if necessary, complete the inherited exception handler and safe Error action/view; verify failure classifications. |
| `NFR-PER-001` | Normal browse and Details pages complete within approximately two seconds for the specified representative dataset under approved single-user test conditions. | Measure normal browse and Details behavior and record the dataset, environment, durations, and method. |
| `NFR-PER-002`; `AC-001` | Public filter/search/page operations execute on the database before row materialization and retrieve only the selected page. | Audit the inherited composed query and its selectable 10/25/50 page sizes. |
| `NFR-USA-001`–`NFR-USA-004` | Navigation, preserved form input, destructive-action intent, and operation feedback support clear use. | Observe representative workflows in the browser and record findings. |
| `NFR-ACC-001`–`NFR-ACC-003` | Accessible control names, keyboard-operated core workflows, meaningful headings, and understandable pagination state. | Inspect semantic markup and exercise keyboard-based interactions. |
| `NFR-REL-001`–`NFR-REL-003`; `AC-005`; `AC-008` | Committed changes persist; rejected writes do not partially apply; current registrations never exceed capacity through normal workflows. | Regress persisted state, failure atomicity, and established final-seat protections; observe refresh/restart persistence where permitted. |
| `NFR-COM-001`–`NFR-COM-002` | Support at least two course-current major desktop browsers and usable laptop/mobile-width pages. | Complete browser and viewport checks in the approved environment. |
| `AC-010` | Executed automated tests cover critical business behavior, including eligibility/capacity and an authorization-sensitive workflow. | Discover and execute the inherited suite, recording the actual test-case counts and outcomes. |
| `AC-011` | Meet the SRS's required security, usability, accessibility, reliability, and compatibility qualities. | Evaluate the required NFR families through the corresponding security, usability, accessibility, reliability, and compatibility checks. |
| `AC-012` | Deploy to an instructor-approved environment and demonstrate the required end-to-end workflows there. | Prepare the tested Release artifact and handoff in Lesson 9; execute deployment and live smoke tests in Lesson 10. |
| `AC-013` | Document prerequisites, configuration, database preparation, and application/test execution. | Finalize the inherited root `README.md` and maintain a repository traceability record. |

**Release-readiness review:** Preserve the accepted CEMS workflows; complete safe error handling, privilege and concurrency reviews, pagination and interface checks, documentation, and Release publication. Record observed local and CI results. Final deployment acceptance (`AC-012`) remains pending until Lesson 10.

## SRS acceptance and operational readiness

Use the approved **SRS v1.4.0**, including CR-005, as the acceptance baseline for its named requirements and `AC-001`–`AC-013`. It specifies bounded Administrator Event pagination and separate, composable Organizer/Administrator roles. Record additional operating decisions for request throttling, database principals, authentication-key storage, backup restoration, retention, incident ownership and dependency maintenance in a **production-readiness register**. This is a record of the decisions and evidence needed to operate CEMS safely. Do not invent SRS identifiers for these controls.

| Engineering concern | Existing SRS relationship | Additional operational decision |
| --- | --- | --- |
| Authorization, anti-forgery, safe error handling | `NFR-SEC-001`–`NFR-SEC-005` | Privileged provisioning, security events and login-abuse policy |
| Registration capacity, persistence and lifecycle | `NFR-REL-001`–`NFR-REL-003` | Restore target, cross-writer transaction rehearsals and incident recovery |
| Public catalog retrieval and performance | `NFR-PER-001`–`NFR-PER-002` | Peak-load defenses, request budgeting and operational monitoring |
| Release documentation and approved deployment | `AC-012`–`AC-013` | Runtime/migration credential separation, key custody, backups and change SOP |
| Usability, accessibility and compatibility | `NFR-USA-*`, `NFR-ACC-*`, `NFR-COM-*` | Accessible throttling, session expiry and account-recovery messaging |

# Feature Preview

Application **hardening** means improving the security and reliability of an existing application. A **regression** occurs when a change breaks a feature that previously worked. The goal is to catch these problems before packaging CEMS for release.

```mermaid
flowchart TD
 A[Browser request] --> B[Authentication and authorization]
 B --> C[Request validation and business rules]
 C --> D[Database constraints and transactions]
 D --> E[Protected CEMS data]
```

This diagram shows complementary security controls, not the exact middleware execution order. Using multiple controls is called **defense in depth**.


Begin with the accepted Lesson 8 dataset: two Organizers owning different future Events, a Participant who can register for an eligible Published Event, and an Administrator who can cancel other Organizers' eligible Events and manage Categories. CEMS already renders a public Published/upcoming catalog with Title/Location search, Category filtering, selectable page sizes of **10, 25, or 50**, preserved criteria, and First/Previous/Next/Last navigation. The Registration service already guards duplicate requests and the final seat; these form the existing application baseline for the final delivery.

A complete final delivery connects those familiar workflows to a controlled operational result. Consider three representative observations:

1. A Visitor selects 25 results per page, combines search with Category, navigates to the last page, and opens Details. The page retains the chosen criteria, and the database returns only the selected Event rows.
2. A Participant posts a duplicate Registration or an Organizer requests a foreign owned Event. The server returns the established controlled refusal and does not modify protected data. An unrelated unexpected server exception instead reaches a generic error response in a non-Development environment, without disclosing SQL or stack details.
3. GitHub Actions builds and tests the application, then produces a Release ZIP. You can identify the source commit and verify the package checksum. In Lesson 10 you will deploy that package and verify the running application.

**Request-to-acceptance workflow:**

```text
approved SRS requirement
    → application/controller/service/database or Razor artifact
    → selected verification procedure
    → observed HTTP/browser/SQL/test result with environment and date
    → traceability status and acceptance decision
```

> **Screenshot placeholder — controlled production error response**
>
> **Illustration needed:** The existing shared-shell generic error page reached after a temporary controlled local test fault in a local non-Development run.
>
> **Expected visible result:** A clear heading, neutral recovery message, and route back to the Events catalog; no exception text, server path, or connection detail.
>
> **Application state:** Temporary *local* Production-mode test fault, no production credentials and no deployed fault.
>
> ![Expected generic error page without sensitive technical details](images/lesson-09/generic-error-response.png)

A hardened CEMS release may produce several distinct outcomes in a single session. A normal account-form POST succeeds within its configured request budget; excessive submissions receive a clear **429** response. An Organizer still sees only owned registration lists, while a dual-role Organizer+Administrator may use the specified foreign-Event read exception. A simulated SQL failure produces the generic Error page and a safe correlation reference. The operator can then identify the exact Release artifact, SQL migration state, recovery owner and incident-response procedure.

Follow this request-to-operation trail in a local demonstration: account-form request → rate-limiter decision → Identity result → cookie/Data Protection → protected Event action → database authority → restricted diagnostics → operator's response. The same request can exercise correct application authorization and still reveal an infrastructure configuration issue worth correcting before deployment.

# Design and Coding

## Inspect the inherited solution

Inspect your existing ***Campus Events*** solution before making changes. The commands use the Cems project names and .NET 11 convention from Lesson 10. Verify your actual solution filename, project paths and TargetFramework before executing them; adjust the examples if your repository differs.

Make sure that you staged and commited the previous lesson:

```cmd
git show -s HEAD
```

**Expected output:** should contain "Lesson 08: Implemented and Verified".

Otherwise, build, test, run, stage, and commit:

```cmd
dotnet build
dotnet test
dotnet run --project src/Cems
git add .
git commit -m "Lesson 08: Implemented and Verified"
```

Then, create a new branch:

```cmd
git switch -c lesson-09
```

## Initialize the final traceability working record

**Requirements traceability** connects each requirement to the implementation and tests that demonstrate it. Record what you actually observed, not what you expect to happen.


The approved SRS provides a requirements traceability matrix and `AC-001` through `AC-013`. Create the repository folder if absent and maintain **`docs/Project1-Traceability.md`**. Carry forward dated records from the Lesson 8 checkpoint with their original provenance. Start with this concise structure:

```markdown
# Project 1 — CEMS traceability and acceptance evidence

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR LESSON SLICE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.

Place pending procedures in the verification/evidence field and enter their observed results after execution.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AC-010 | tests/Cems.Tests/ | NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Record discovery, actual result, and date. |
| AC-012 | Release publication; approved host | NOT EXECUTED | PARTIAL | Host, URL, migration, and live smoke evidence pending. |

## Evidence context

Date: Pending | Environment / dataset: Pending | Procedure / command or scenario: Pending | Observed outcome: Not executed | Commit / repository reference: Pending
```

Preserve inherited records with their originating date and environment, and enter the actual implementation and execution information already available.

**Expected checkpoint:** `docs/Project1-Traceability.md` exists with a requirement/status template consistent with the approved SRS.

Create **`docs/Production-Readiness.md`** alongside the SRS traceability record. Record operational controls separately from `AC-001`–`AC-013`:

```markdown
| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Account endpoints and HTTP tests | Pending limiter test | NOT VERIFIED | Choose limiter budget and lockout policy |
| OPS-HTTP-LOG | Application/host operator | HTTP logging middleware and restricted diagnostic sink | Pending metadata and redaction check | NOT VERIFIED | Approve fields, access and retention |
| OPS-SQL | Deployment operator / DBA | Runtime and migration identities | Pending privilege review | NOT VERIFIED | Confirm approved principal separation |
| OPS-RECOVERY | Backup operator | Isolated SQL recovery | Pending rehearsal | NOT VERIFIED | Confirm restore access and target |
```

Use `VERIFIED`, `NOT VERIFIED`, `INCONCLUSIVE`, `NOT APPLICABLE`, `BLOCKED—HOST NOT SPECIFIED`, or `BLOCKED—POLICY UNDECIDED` to describe the control decision. Include the person responsible for each follow-up. Maintain the independent SRS requirement statuses in `docs/Project1-Traceability.md`.

## Harden the inherited unexpected-error response

An expected refusal, such as an invalid form or a prohibited operation, is different from an unexpected exception. Give users useful feedback for expected refusals and a generic error for unexpected failures. Keep technical diagnostics restricted.


**Hardening** means reducing weaknesses in an existing application without changing its required behavior. Start with unexpected errors: users need a useful message, not internal exception details.

A user who submits an invalid form or lacks authorization has encountered an *expected* refusal. A database outage or unhandled application exception is an *unexpected* fault. The latter must not show exception internals to the browser (`NFR-SEC-005`). Lesson 1 established `Views/Shared/Error.cshtml`; use that shared view for the production-safe error response.

First inspect the existing non-Development branch in `src/Cems/Program.cs`:

```csharp
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}
```

Retain the inherited middleware ordering and centralize unexpected-fault handling in the configured exception middleware. In `src/Cems/Controllers/HomeController.cs`, inspect the existing `Error()` action. If missing or inappropriate, use this response that requires no fault details from request input and does not cache error content:

```csharp
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Error()
{
	Response.StatusCode = StatusCodes.Status500InternalServerError;
	return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
```

Preserve the established route and `ErrorViewModel` return type, correcting only a contract mismatch if one exists. `Activity.Current` comes from `System.Diagnostics`, as in the MVC template controller. Keep the Error action reachable by the exception middleware for both GET and POST failures. `UseExceptionHandler` normally preserves the error status; the explicit assignment states the intended HTTP 500 response.

Keep the inherited shared Error view and `ErrorViewModel` in agreement, and render neutral, navigable content:

**File: `src/Cems/Views/Shared/Error.cshtml`**

```cshtml
@model ErrorViewModel

@{
	ViewData["Title"] = "Something went wrong";
}

<h1>Something went wrong</h1>

<p role="alert">We could not complete your request. Please try again later.</p>

<p><a asp-controller="Events" asp-action="Index">Return to Events</a></p>

@if (Model?.ShowRequestId == true)
{
	<p><strong>Reference:</strong> <code>@Model.RequestId</code></p>
}
```

Keep the controller and shared view consistent on `ErrorViewModel`. An optional request identifier helps correlate a browser error with restricted server diagnostics. Render a neutral message and navigation link while protecting exception messages, stack traces, SQL text, connection strings, and server file paths. Handle `/Account/AccessDenied`, HTTP 404, field-validation, and capacity refusals through their established routes.

**Expected checkpoint:** The configured non-Development handler serves the shared generic Error page with HTTP 500, while normal validation and authorization use their established responses.

## Apply bounded abuse prevention and review account security

A rate limit sets a request budget for a period of time. A fixed window resets the budget at regular intervals; a partition gives a particular client or group its own budget. HTTP 429 means the request exceeded the limit. Identity lockout instead limits repeated failed sign-in attempts for an account.


A rate limit controls how many requests a client can make during a period of time. It helps protect account forms from excessive requests; it does not replace authentication or authorization.

CEMS exposes two different public forms: `/Account/Login` authenticates an existing user, while `/Account/Register` creates an account. Both accept requests before the user is authenticated. A password policy protects the quality of stored credentials; it does not limit how many guesses an attacker can submit. The inherited sign-in call currently passes `lockoutOnFailure: false`:

```csharp
var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);
```

Use two complementary controls: a request-rate budget at the HTTP boundary and a deliberate Identity account-lockout policy. For the first exercise, create a small, reproducible fixed-window budget for account-form POST requests. **The numbers below are lab values**, chosen to make a limited sequence of test requests observable; an operator selects production limits using traffic patterns, shared campus networks, and a documented abuse policy.

In **`src/Cems/Program.cs`**, add these namespaces:

```csharp
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
```

Before `builder.Build()`, register a named policy:

```csharp
builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

	options.AddPolicy("account-post", context =>
		RateLimitPartition.GetFixedWindowLimiter(
			partitionKey: $"{context.Request.Path.Value?.ToLowerInvariant()}:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}",
			factory: _ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = 5,
				Window = TimeSpan.FromMinutes(1),
				QueueLimit = 0,
				AutoReplenishment = true
			}));

	options.OnRejected = async (context, cancellationToken) =>
	{
		context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
		if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
		{
			context.HttpContext.Response.Headers["Retry-After"] =
				Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
		}
		await context.HttpContext.Response.WriteAsync(
			"Too many attempts. Please try again later.", cancellationToken);
	};
});
```

`Request.Path` gives Login and account creation distinct budgets. The IP address is one useful local partition key, but students sharing a campus NAT may share that budget. The `unknown` fallback likewise groups requests without a resolved remote address. Never trust a client-supplied `X-Forwarded-For` value directly; production forwarded headers require an explicitly trusted proxy/network and the host's documented configuration. A multi-instance deployment also requires a shared enforcement strategy or an upstream limit if a global budget is intended.

In the request pipeline, insert rate limiting **after routing** and before authentication and authorization, keeping the other middleware in its established order:

```csharp
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
```

In **`Controllers/AccountController.cs`**, add `using Microsoft.AspNetCore.RateLimiting;` and decorate the two existing account-form **POST** actions, alongside their current action and anti-forgery attributes:

```csharp
[HttpPost]
[AllowAnonymous]
[EnableRateLimiting("account-post")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model)
```

Apply the same attribute to `AccountController.Register(RegisterViewModel model)`. Leave their GET actions and the Participant's **Event** registration action, `RegistrationsController.Register`, on their existing contracts. Account creation and Event registration have different users, threats, and business invariants. An additional limit for costly public search or Event-registration requests should be designed from measured cost and authenticated-user behavior rather than copied from this login budget.

Exercise the policy with real HTTP requests using a valid anti-forgery token: an allowed form POST, enough further POSTs from the same partition to exceed its budget, and a fresh allowed request once the budget replenishes. Expect **HTTP 429** and the generic retry message on rejection. Confirm that a rejected account-creation request creates no `ApplicationUser` row. Repeat a normal login/logout path to confirm it still works; give users a readable error that does not disclose account existence. For integration tests, use an isolated limiter instance or a short test-specific window so test order and shared addresses do not affect unrelated cases.

Next, review Identity configuration in `Program.cs` and compare these alternatives:

| Control | CEMS decision to evaluate | Operational trade-off |
| --- | --- | --- |
| `PasswordSignInAsync(..., lockoutOnFailure: false)` | Failed passwords do not increment the Identity lockout counter through this call | No account-targeted lockout; HTTP abuse protection becomes more important |
| Identity lockout with `lockoutOnFailure: true` and configured thresholds | Account may be temporarily locked after repeated failed attempts | Reduces sustained guessing but may let attackers lock out other people |
| Rate limit partitioned by remote IP or authenticated principal | Controls request volume at the HTTP boundary | Shared campus NAT, proxy configuration, and distributed traffic affect fairness |
| MFA, confirmed accounts, recovery flows | Requires institutional identity and recovery decisions | Stronger account protection with added recovery and accessibility obligations |

If enabling Identity lockout, configure the threshold and duration intentionally, add lockout-specific tests, and retain a non-enumerating sign-in response. This exercise keeps the inherited sign-in semantics while examining the choice; do not switch the Boolean without adjusting tests and the user experience.

**Checkpoint:** Login and account creation use an active endpoint policy. The HTTP evidence contains an allowed response, a 429 refusal, a recovery request, and unchanged database state on a rejected create. Record the chosen Identity lockout decision and its effect on legitimate users.

## Configure production-safe HTTP request logging

HTTP logging records selected details about requests and responses. An allowlist identifies exactly which fields may be recorded. Keep passwords, cookies, tokens and request bodies out of these logs.


HTTP logging records information about requests and responses. Record only the information needed to diagnose problems, such as status codes and duration, rather than passwords or form contents.

ASP.NET Core provides `ILogger` and framework diagnostic events, but that does not mean CEMS automatically retains a complete request/response record. Add a **metadata-only HTTP logging** boundary so an operator can identify a request's method, path, final status and duration without capturing login form values, session credentials or participant rosters. This is distinct from the application-specific security events recorded later in this lesson; neither automatically provisions centralized log storage or distributed tracing.

In **`src/Cems/Program.cs`**, add the namespace:

```csharp
using Microsoft.AspNetCore.HttpLogging;
```

Before `builder.Build()`, register HTTP logging with an explicit allowlist of fields instead of the middleware defaults or `HttpLoggingFields.All`:

```csharp
builder.Services.AddHttpLogging(options =>
{
	options.LoggingFields =
		HttpLoggingFields.RequestMethod |
		HttpLoggingFields.RequestPath |
		HttpLoggingFields.ResponseStatusCode |
		HttpLoggingFields.Duration;
	options.CombineLogs = true;
});
```

`CombineLogs` combines enabled request, response and duration information into one completed-request log entry. The selected fields **exclude** query strings, request/response headers, cookies, request/response bodies, form fields and passwords. The request path can still contain route identifiers, so restrict access to these logs and avoid including sensitive values in URL path segments; excluding the query string does not make every URL safe to log.

In the existing middleware pipeline, add:

```csharp
app.UseHttpLogging();
```

Place it **after any host-approved trusted forwarded-header processing**, if configured, and **before** the existing non-Development `UseExceptionHandler` branch and other components that may short-circuit a request. Keep the existing error handler, routing, rate limiter, authentication, authorization and endpoint order intact. This placement permits the HTTP logger to observe the final response status of handled faults (HTTP 500) and rate-limit refusals (HTTP 429) as well as normal requests. Do not accept arbitrary forwarded headers to improve log attribution.

The `Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware` category must be enabled at `Information` for these messages to appear. Merge this entry into the **existing** `Logging:LogLevel` configuration of the chosen local test environment (for example, `appsettings.Development.json`); do not replace the application's other logging levels. Enable the same category through isolated test-host configuration when exercising the non-Development HTTP 500 path:

```json
{
	"Logging": {
		"LogLevel": {
			"Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware": "Information"
		}
	}
}
```

The approved deployment operator must separately decide whether to enable this category on the host, which logging provider/sink receives it, who can read it, how long it is retained, and how it is protected. Do not create a public log endpoint, commit raw production logs, or enable request/response body logging to make the demonstration easier. The selected metadata helps explain an HTTP result; it does not replace `ILogger` security-event records, SQL Server diagnostics or distributed traces. See the appendix section [Logs, metrics, traces, and correlation](#logs-metrics-traces-and-correlation) for the broader observability model, and the [ASP.NET Core HTTP logging reference](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-logging/?view=aspnetcore-10.0) for middleware options.

On an isolated test host, capture the middleware's output for (1) a normal public GET, (2) a rate-limited account-form POST that produces **HTTP 429** using a valid anti-forgery token, and (3) an controlled unexpected fault handled as **HTTP 500** in non-Development. Use fictional identities and credentials. Confirm that the captured entries contain the expected method, path, status and duration, while password values, anti-forgery tokens, cookies, query parameters, connection strings and roster contents do **not** appear. Record sanitized evidence, the logging category, sink, owner, access/retention decision and observed results under `OPS-HTTP-LOG` in `docs/Production-Readiness.md`. If the hosting log sink or policy is undecided, mark the deployed control as pending rather than VERIFIED.

**Checkpoint:** The isolated host records bounded HTTP request/response metadata for a normal response, HTTP 429 and handled HTTP 500; captured logs exclude the tested sensitive values. The production logging destination, access and retention decisions have named owners.

## Review authorization, anti-forgery, and secret boundaries

Review protected operations systematically. Role-aware navigation helps users discover permitted features; server authorization enforces access to each operation. Inspect the inherited controller/service decisions and record any correction required by the SRS:

| Operation family | Authoritative server decision | Protected state or information boundary |
| --- | --- | --- |
| Participant Registration creation | Authenticated Participant; eligible Published/upcoming Event, no current duplicate, remaining capacity | Current Registration count and Event capacity/status |
| Participant cancellation | Authenticated Participant; current Registration belongs to the signed-in user and cancellation occurs before Event start | Other users' Registrations and current count on refusal |
| Organizer Create/Edit/Publish/Cancel/Delete | Organizer role, server-assigned owner, persisted ownership, Event status/time/capacity rules | Event owner, lifecycle, capacity, and related rows |
| Organizer participant oversight | **Organizer membership required**; owner-scoped Event query with explicit **dual-role** foreign-owner read exception; Administrator-only is denied | Participant names/emails on foreign Events |
| Administrator Event oversight/cancellation | Administrator role and eligible future Published Event | Original `OrganizerId` and Event relationships |
| Administrator Organizer grant/removal | Administrator role; only `Organizer` membership on an existing account | Account identity and unrelated roles |
| Administrator Category changes | Administrator role, normalized uniqueness and referenced-Category restrictions | Existing Category and Event rows |

Audit direct URLs as well as the rendered menu. In particular, the Administrator-only session should see **no** `View Registrations` link on `/Admin/Events` and must be denied a forged direct request; the dual-role session should see the link and follow it; the Organizer-only session should see it on owned `/Events/Manage` cards, including Draft and Cancelled. Keep anti-forgery and denied-response data checks separate from link-discovery checks. Review every state-changing form's use of POST and anti-forgery validation, including Login/Logout, Event management, Registration, Category, and role-management commands. Enforce anti-forgery validation through the applicable controller/filter configuration and emit tokens in state-changing forms. Keep GET requests read-only. Observe that role changes may require a fresh sign-in for existing cookie claims to reflect the new membership.

Inspect ignored local secrets, connection-string configuration, and Development seed account initialization. Keep `SeedAccounts:Organizer:*` and `SeedAccounts:Administrator:*` credentials confined to approved Development configuration; production secrets come from the deployment platform's protected configuration. Verify tracked files do not contain actual credentials. Correct material defects at their server or configuration boundary and note each change against its requirement.

## Define production configuration, database principals, and session-key custody

A database **principal** is an identity that can receive database permissions. The application needs ordinary data access; a migration identity changes the schema. A Data Protection **key ring** is a collection of cryptographic keys used to protect information such as authentication cookies.


A database principal is an identity with database permissions. The running application and the process that changes the database structure need different permissions. A key ring is the collection of keys ASP.NET Core uses to protect items such as authentication cookies.

A successful local connection does not define an appropriate production authority. Inventory the values that allow CEMS to start, authenticate users, reach SQL Server, and maintain login sessions. Use the `TargetFramework` and versions in the actual project file; the accepted application targets **`net11.0`** and uses ASP.NET Core Identity with EF Core SQL Server packages from the `10.0` line.

Create **`docs/Production-Readiness.md`**. Begin with an environment/configuration table, using names and owners rather than secret values:

| Configuration or asset | Development source | Production owner or source | Required review |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User secrets/local protected configuration | Hosting secret store or approved managed identity | Correct target, encrypted transport, least-privilege account |
| `SeedAccounts:*` | Lesson 4 Development-only user secrets | No Development seed credentials deployed | Development seeding remains gated by environment |
| `ASPNETCORE_ENVIRONMENT` | Local launch profile | Host deployment configuration | Expected middleware and error behavior |
| Application time-zone identifier | Approved application time-zone policy | Host config and policy owner | Same interpretation on every server; DST rules |
| Identity application cookie | Identity cookie configuration | Application/deployment owner | Secure transport, `HttpOnly`, lifetime and renewal |
| ASP.NET Core Data Protection key ring | Local developer profile | Protected persistent storage and key custodian | Survives restart and is shared when multiple instances serve the same app |
| Proxy, TLS, ports, SQL network access | Local development host | Infrastructure operator | Only trusted forwarding sources; encrypted external traffic; restricted SQL access |

Distinguish **database instance administration** from **application administration**. SQL Server's `sa` login and `sysadmin` server role are not CEMS's `Administrator` Identity role; the latter governs web application operations and cannot by itself administer the SQL instance. Add a privilege matrix:

| Authority | CEMS responsibility | Privileges that belong elsewhere |
| --- | --- | --- |
| Application runtime SQL principal | Execute the EF Core/Identity queries and writes required by normal requests | Server administration, schema migration, unrestricted `db_owner`, `sa` |
| Migration/deployment SQL principal | Apply reviewed EF Core migrations during authorized releases | Everyday web request processing |
| SQL Server instance administrator / DBA | Manage instance, provision protected accounts, coordinate backups and restore privileges | Automatic use as the application's connection identity |
| Identity/security authority | Approve privileged-user provisioning and role governance when independent separation is required | Automatic equivalence with CEMS Organizer or Administrator |
| Data/privacy owner | Approve access to registration information, retention, disclosure and incident decisions | Authority merely because a person knows the database password |

A least-privilege runtime login must be tested against **actual CEMS requests**, including Identity account changes, Category operations, Registration writes, and queries with EF-generated SQL. A blanket assumption about `db_datareader` and `db_datawriter` is not a substitute for evaluating table/schema permissions. Keep the migration connection under the deployment operator's control, not in the normal application's secret set. Prefer integrated or managed identity where supported; otherwise use separately stored, rotated secrets with named custodians. Never enter a genuine `sa` password into a classroom configuration example.

Review application cookies and key persistence together. Identity protects its authentication tickets using ASP.NET Core Data Protection; password hashes in the Identity database serve a *different purpose*. If a host replaces an ephemeral key ring on restart, previously valid cookies may become unreadable. Define the protected key-ring location, key-encryption mechanism, service identity permissions, backup/rotation method, and sharing rules for a multi-instance deployment. Cookie configuration should use HTTPS-only transport in production, `HttpOnly`, an appropriate `SameSite` setting, and explicit expiration/renewal decisions. Configure forwarded-header processing only for known proxies before middleware relies on the forwarded scheme or client address. Verify the deployed TLS boundary and HSTS configuration on the real host.

Review the host process identity separately from its SQL login: the operating-system account should have only the file, socket, key-ring and logging permissions required to run CEMS. Restrict listening ports and administration interfaces; a low-privilege process is valuable even when the SQL connection is narrowly scoped.

Review secrets and credential lifecycle: who creates the runtime credential, who rotates it, how a compromised credential is revoked, how configuration changes are deployed without a source-code commit, and who can access diagnostic logs or key backups. Compare `appsettings.json`, `appsettings.Development.json`, ignored files, repository history, user secrets, and hosting settings. Keep credential values, recovery keys and participant data out of the review record.

**Checkpoint:** `docs/Production-Readiness.md` contains the configuration inventory, five-authority privilege matrix, key/cookie policy, network/TLS assumptions, owners and pending host decisions. A runtime connection cannot be substituted for the migration administrator merely to get a successful deployment.

The authorization review also includes who can grant or revoke privileges. CEMS retains the `Organizer AND (owner OR Administrator)` rule for registration oversight. Compare the Administrator's ability to grant itself Organizer membership with the separate identity authority identified in the privilege matrix. Keep role assignment, application mutation rights and SQL Server administration as distinct powers.

## Review the catalog, scope-specific queries, and page state

**Materialization** converts database query results into objects in application memory. Apply filtering, sorting and pagination before materialization so SQL Server returns only the records you need.


Trace the inherited public `EventsController.Index` query from filter construction through terminal materialization. Its accepted contract is selectable `pageSize` values **10, 25, or 50**, with query filtering, counts, and deterministic ordering before fetching a bounded page. A conceptual sketch of the required sequence is:

```csharp
// Representative extract from the inherited catalog action, after input validation.
var now = _timeProvider.GetLocalNow().DateTime;
IQueryable<Event> query = _context.Events.AsNoTracking()
	.Include(e => e.Category)
	.Where(e => e.Status == EventStatus.Published && e.StartDateTime > now);

if (!string.IsNullOrWhiteSpace(search))
{
	var searchTerm = search.Trim();
	query = query.Where(e => e.Title.Contains(searchTerm) || e.Location.Contains(searchTerm));
}

if (categoryId.HasValue)
{
	query = query.Where(e => e.CategoryId == categoryId.Value);
}

var totalCount = await query.CountAsync();
var pageRows = await query.OrderBy(e => e.StartDateTime).ThenBy(e => e.Id)
	.Skip((int)offset).Take(currentPageSize).ToListAsync();
```

The inherited action validates `currentPageSize`, computes a safe `offset`, and projects the page rows into `EventSearchViewModel` as established in Lesson 3. Inspect parameter normalization, last-page clamping, empty-state behavior, retained search/Category/page-size links, and page-size validation against the accepted implementation and SRS §11. Confirm that `CountAsync` counts the filtered match set, Category data is eagerly available for the page, and row materialization follows database-side filtering and paging.

Review `AdminController.Events` separately using the Lesson 8 `AdminEventsViewModel`: the `CountAsync` query must cover **all statuses and owners**, and only ordered selected rows may be materialized with `Skip((int)offset).Take(pageSize)`. Check 10/25/50, 400 invalid size, normalized empty/over-range pages, first/last links, and POST redirect retention after cancellation. This is a distinct `FR-ADM-003` contract, not the public `FR-SRH-009` filter.

Also review Event Details availability, Participant My Registrations user scope, Organizer Registrations authorized Event-first query, and Administrator cross-owner list with its intentional broader scope. For each, ask whether a query materializes too early, loads unnecessary columns, triggers per-row navigation lookups, or leaks another actor's data. Diagnose an N+1 pattern by tracing repeated per-row database requests. Keep the correction bounded to the identified query behavior.

**Expected checkpoint:** Document query eligibility, database-side filtering and paging, stable ordering, preserved page state, and role-specific data scope. Apply any required bounded correction and inspect the resulting query path.

A request budget is not a substitute for bounded SQL work. In addition to the public 10/25/50 pagination checks, inspect how an unusually broad search, a large Administrator Event list, or repeated authorized roster requests affect database load. Preserve the Event-row transaction as the authoritative Registration and capacity decision even when other data is cached.

## Review static asset delivery for production

Inspect the inherited `Program.cs` and retain the endpoint-based static asset configuration introduced in Lesson 2. The relevant endpoint-mapping excerpt is:

```csharp
app.MapStaticAssets();
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();
```

Preserve the existing middleware pipeline, authorization policies, and other endpoint mappings. If `UseStaticFiles()` is still present, retain it only for an identified additional file-serving requirement and review its ordering to avoid bypassing optimized asset endpoints. Do not introduce a second default controller route.

Build and publish the Release artifact using the existing delivery procedure. Inspect the rendered HTML and browser Network panel for public CSS and JavaScript resources, including fingerprinted URLs, cache headers, and negotiated compression. Follow the supplementary production verification activity in the appendix under [Static asset delivery, caching, and compression](#static-asset-delivery-caching-and-compression). Record actual observations in the production-readiness evidence record; do not treat an assumed optimization as a measured result.

## Audit dependencies and release inputs

A direct dependency is a package your project references. A transitive dependency is a package required indirectly by another package. An advisory describes a known security problem; review its severity and whether the affected version is used. **Provenance** identifies how and from which inputs a release was produced.


The source repository is only one input to a CEMS release. NuGet packages, transitive dependencies, the SDK, migration tools, and publish inputs also affect the deployed application. Record their provenance before producing the Release artifact.

From the solution root, inspect the installed tooling and package graph:

```cmd
dotnet --info
dotnet list .\src\Cems\Cems.csproj package --include-transitive
dotnet list .\tests\Cems.Tests\Cems.Tests.csproj package --include-transitive
```

Run the vulnerability listing supported by the installed SDK. On recent SDKs the command is:

```cmd
dotnet package list .\src\Cems\Cems.csproj --vulnerable --include-transitive
dotnet package list .\tests\Cems.Tests\Cems.Tests.csproj --vulnerable --include-transitive
```

If your installed SDK uses the older verb order, use `dotnet list <project> package --vulnerable --include-transitive`. Preserve the command, advisory source, package name and version, advisory identifier, severity, and decision in your traceability notes. A blocked advisory feed requires an available source or a follow-up review; guessing a clean result is not a substitute for an audit.

For each finding, decide whether to update a direct reference, review a transitive dependency, isolate a temporary exposure, or document an approved exception with a next-review date. Test compatibility with the project's `net11.0` target and EF Core/Identity version family. A package upgrade is a reviewed application change: restore, build, run focused tests, and rerun the cumulative suite.

Inspect the release inputs for accidentally tracked configuration files, credential samples, database dumps, registration-list exports, local test databases and generated artifacts. Compare ignored and tracked files with `git status --short` and `git ls-files`. Record the source commit and a SHA-256 digest for the produced release archive or deployment file; the digest identifies exactly which bytes were approved and handed off.

**Checkpoint:** The dependency review identifies the SDK, direct and transitive packages, vulnerability findings or advisory-feed issue, decisions and a release-input inventory. Keep resolved findings and pending actions linked to a specific repository revision.

## Coordinate Event lifecycle mutations

Two requests can attempt to change the same Event at the same time. An **invariant** is a rule that must always remain true, such as registrations never exceeding capacity. A transaction provides **atomicity**: its changes succeed together or are rolled back.

```mermaid
sequenceDiagram
 participant A as Request A
 participant D as SQL Server
 participant B as Request B
 A->>D: Acquire Event lock
 B->>D: Request same lock (wait)
 A->>D: Check capacity, register, commit
 D-->>B: Lock available
 B->>D: Recheck capacity
 D-->>B: No seat available
```

This example assumes A obtains the lock first. `UPDLOCK` takes update locks during the read; `HOLDLOCK` applies serializable locking semantics to the referenced table. Keep the decision and write inside the transaction, and use parameterized SQL for the Event identifier.


Concurrency occurs when operations overlap in time. A transaction groups database changes, and a lock helps coordinate competing operations so they cannot violate the same business rule.

Lesson 6's Publish/Organizer Cancel and Lesson 8's Administrator Cancel correctly check state and time **sequentially**, but they do not yet join the SQL Server Event-row coordination used by Lesson 7's Register/Capacity Edit. A concurrent Edit could alter `StartDateTime` or status between another writer's read and update. Coordinate these writers in the Lesson 9 branch while retaining the earlier lesson checkpoints as reproducible project history.

**File: `src/Cems/Services/EventWriteLock.cs`** — centralize the same SQL Server `UPDLOCK, HOLDLOCK` convention used in `RegistrationService` and inherited `LoadOwnedEventForUpdateAsync`. A transaction must already be open when this helper runs. Keep the SQL parameterized through `FromSqlInterpolated`.

```csharp
using Cems.Data;
using Cems.Models;
using Microsoft.EntityFrameworkCore;

namespace Cems.Services;

public static class EventWriteLock
{
	public static Task<Event?> LoadAsync(ApplicationDbContext context, int eventId)
	{
		return context.Events.FromSqlInterpolated($@"
			SELECT * FROM [Events] WITH (UPDLOCK, HOLDLOCK)
			WHERE [Id] = {eventId}").SingleOrDefaultAsync();
	}
}
```

After adding the helper, remove the duplicate raw SQL from two inherited writers so there is **one documented Event-lock acquisition protocol**:

**File: `src/Cems/Services/RegistrationService.cs`** — replace the `FromSqlInterpolated` Event acquisition inside `TryRegisterAsync` with:

```csharp
var eventItem = await EventWriteLock.LoadAsync(_context, eventId);
```

Do not change its outer transaction, post-lock eligibility checks, duplicate check, capacity recount, unique-index handling, or commit/rollback behavior. This refactor is behavior-preserving for Register, not an alternative to the authoritative transaction.

**File: `src/Cems/Controllers/EventsController.cs`** — replace the inherited `LoadOwnedEventForUpdateAsync` body with:

```csharp
private async Task<Event?> LoadOwnedEventForUpdateAsync(int id, string organizerId)
{
	var eventItem = await EventWriteLock.LoadAsync(_context, id);
	return eventItem?.OrganizerId == organizerId ? eventItem : null;
}
```

This helper must be called inside its existing Edit/DeleteConfirmed transaction. It still performs the trusted owner check **after** acquiring the Event row. Retain `EventNotFound()` for missing and foreign records.

**File: `src/Cems/Controllers/EventsController.cs`** — add `using Cems.Services;`. In Publish and Organizer Cancel, authenticate/resolve the Organizer as before, **then** use the following transaction pattern. Apply the same structure separately to each action, preserving its existing method-level `[HttpPost]`, `[Authorize(Roles = RoleNames.Organizer)]`, and `[ValidateAntiForgeryToken]` annotations. The example is the **complete Publish body**; do not replace `Edit`'s existing lock or remove its validations:

```csharp
[HttpPost]
[Authorize(Roles = RoleNames.Organizer)]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Publish(int id)
{
	var organizer = await _userManager.GetUserAsync(User);
	if (organizer is null) return Challenge();

	await using var transaction = await _context.Database.BeginTransactionAsync();
	var eventItem = await EventWriteLock.LoadAsync(_context, id);
	if (eventItem is null || eventItem.OrganizerId != organizer.Id)
	{
		await transaction.RollbackAsync();
		return EventNotFound();
	}
	if (eventItem.Status != EventStatus.Draft)
	{
		await transaction.RollbackAsync();
		TempData["ErrorMessage"] = "Only a Draft Event can be published.";
		return RedirectToAction(nameof(Manage));
	}
	if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
	{
		await transaction.RollbackAsync();
		TempData["ErrorMessage"] = "A Draft Event can be published only before its start date and time.";
		return RedirectToAction(nameof(Manage));
	}

	eventItem.Status = EventStatus.Published;
	await _context.SaveChangesAsync();
	await transaction.CommitAsync();
	TempData["StatusMessage"] = $"{eventItem.Title} was published.";
	return RedirectToAction(nameof(Manage));
}
```

For **Organizer Cancel**, perform the same authenticated owner check **after locking the Event** and use `Status == Published && StartDateTime > _timeProvider.GetLocalNow().DateTime`; update to `Cancelled`, save, and commit. For missing/foreign resources use `EventNotFound()`; for ineligible status/time use the existing controlled messages and roll back. Never grant cross-owner Organizer cancellation to dual-role accounts: UC-005 remains owner-scoped.

**File: `src/Cems/Controllers/AdminController.cs`** — add `using Cems.Services;` and update only the cancellation POST's decision/persistence block, retaining class-level `[Authorize(Roles = RoleNames.Administrator)]` and the existing `page`/`pageSize` redirect state:

```csharp
await using var transaction = await _context.Database.BeginTransactionAsync();
var eventItem = await EventWriteLock.LoadAsync(_context, id);
if (eventItem is null)
{
	await transaction.RollbackAsync();
	return NotFound();
}
if (eventItem.Status != EventStatus.Published)
{
	await transaction.RollbackAsync();
	TempData["ErrorMessage"] = "Only a Published Event can be cancelled.";
	return RedirectToAction(nameof(Events), returnRoute);
}
if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
{
	await transaction.RollbackAsync();
	TempData["ErrorMessage"] = "A Published Event can be cancelled only before it starts.";
	return RedirectToAction(nameof(Events), returnRoute);
}

eventItem.Status = EventStatus.Cancelled;
await _context.SaveChangesAsync();
await transaction.CommitAsync();
TempData["StatusMessage"] = $"{eventItem.Title} was cancelled by an Administrator.";
return RedirectToAction(nameof(Events), returnRoute);
```

Do not accidentally leave the old unlocked Event lookup above this block. The `returnRoute` is the previously normalized `page`/`pageSize` state and does not grant permission. Existing `Edit`/`DeleteConfirmed` already lock Event rows; `RegistrationService.TryRegisterAsync` also locks the Event before recounting. All relevant writers should use the **same row** as coordination point, acquire it before assessing mutable Event state, keep transactions short, and maintain a consistent lock order. `UPDLOCK/HOLDLOCK` provides SQL Server-specific coordination; an in-memory EF Core provider or SQLite requires different verification. Database deadlocks/timeouts remain possible operational failures and should be diagnosed rather than silently converted to business-rule refusals.

**Checkpoint:** With two writers, the second decision sees the first committed state. If Edit moves an Event's start into the past before Publish/Cancel obtains the lock, the latter refuses. If Publish/Cancel locks and commits first, a later Edit sees the new status and applies only its documented current-state rules. Every refusal leaves the persisted Event unchanged.

## Coordinate participant cancellation with Event edits

Cancellation changes the number of current registrations. An Event capacity edit may depend on that same count. Both operations must follow the shared locking convention so neither makes a decision using outdated data.


Cancellation and editing can affect the same Event at the same time. Coordinate both operations using the existing locking convention so each decision uses consistent data.

The Lesson 7 `RegistrationsController.Cancel` first reads its owned Registration and associated Event start time without acquiring the Event lock. A competing Edit can change that start time before the delete commits. Registration cancellation does not increase capacity, but its **time eligibility and ownership** still require an authoritative current-state decision.

**File: `src/Cems/Controllers/RegistrationsController.cs`** — add `using Cems.Services;` (already imported for `RegistrationService`). Keep authentication and anti-forgery. Replace only the body of the current Cancel POST with this complete pattern:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Cancel(int id)
{
	var currentUser = await _userManager.GetUserAsync(User);
	if (currentUser is null) return Challenge();

	// Identify the Event without trusting this preliminary read for final authorization.
	var target = await _context.Registrations.AsNoTracking()
		.Where(item => item.Id == id && item.UserId == currentUser.Id)
		.Select(item => new { item.EventId })
		.SingleOrDefaultAsync();
	if (target is null) return NotFound();

	await using var transaction = await _context.Database.BeginTransactionAsync();
	var eventItem = await EventWriteLock.LoadAsync(_context, target.EventId);
	if (eventItem is null)
	{
		await transaction.RollbackAsync();
		return NotFound();
	}

	var registration = await _context.Registrations.SingleOrDefaultAsync(item =>
		item.Id == id && item.UserId == currentUser.Id && item.EventId == eventItem.Id);
	if (registration is null)
	{
		await transaction.RollbackAsync();
		return NotFound();
	}
	if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
	{
		await transaction.RollbackAsync();
		TempData["ErrorMessage"] = "A Registration can be cancelled only before the Event begins.";
		return RedirectToAction(nameof(Mine));
	}

	_context.Registrations.Remove(registration);
	await _context.SaveChangesAsync();
	await transaction.CommitAsync();
	TempData["StatusMessage"] = "Your Registration was cancelled and the place is available again.";
	return RedirectToAction(nameof(Mine));
}
```

The preliminary lookup only supplies `EventId`; it does not authorize deletion. The transaction acquires the Event lock first, then rechecks that this **current Registration ID** still belongs to the signed-in user and Event, and that the Event has not started. If Edit commits a new start time first, cancellation respects it; if cancellation commits first, subsequent Edit observes the updated Registration count. The existing uniqueness/FK constraints still apply, and a denied cancellation must not delete someone else's row.

## Establish a consistent application-time policy

UTC is a common time reference independent of the server’s location. A fixed clock lets tests reproduce the same instant. A local wall-clock value, such as 10:00 AM, needs a shared time-zone policy to have a consistent meaning.


CEMS currently uses `TimeProvider.GetLocalNow().DateTime`, Razor `datetime-local`, and SQL Server `datetime2` without storing an offset or zone. These model a **wall-clock schedule** that assumes a shared application-local zone; a fixed UTC−04 test clock is a test convention, not proof of an approved deployment policy. Do not infer the intended campus zone from a student machine or a web request.

Use the approved application time-zone identifier and daylight-saving time (DST) policy. DST can make a local time occur twice or not occur at all. Validate the configuration at startup and convert the injected UTC clock to the configured zone whenever you evaluate eligibility. For example, a central clock abstraction may compute `TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), configuredZone).DateTime`. Do not rely on the server’s local zone. Verify the application behavior locally now; verify the cloud host in Lesson 10.

Add fixed-clock test cases on both sides of an Event's exact start, including a host configured to a *different* time zone from the chosen application zone, and explicit tests for the selected DST policy. If the zone/DST policy has not yet been approved, record the deployment item as **BLOCKED—POLICY UNDECIDED**, not VERIFIED. This is a deployment decision, not a reason to invent an institutional time zone for CEMS.

Use the same explicitly selected application time zone for Event eligibility and operational interpretation, but record security-event timestamps in UTC. A trace ID connects a request to its event without placing credentials or participant contact information in the log.

## Classify data exposure and record bounded security events

CEMS registration oversight is not just an Event query: it reveals participant identity information. Map each field to its purpose and all places where it might appear, including browser output, SQL tables, diagnostic logs, backups, screenshots, and test fixtures.

In **`docs/Production-Readiness.md`**, complete this inventory with the responsible data owner and approved retention decision:

| Data or association | Used for | Ordinary authorized audience | Exposure and retention question |
| --- | --- | --- | --- |
| `ApplicationUser.DisplayName` and `Email` | Account display, sign-in, contact identity, registration roster | Account holder; permitted Organizer roster; relevant Administrator account workflow | Does any exported roster or test screenshot retain participant details? |
| Identity role membership and login state | Authorization and account governance | Server components and authorized role administrators | Who can inspect grants or diagnose rejected sign-ins? |
| `Event.OrganizerId` | Ownership and foreign-Event access decisions | Server authorization, approved management views | Are owner identifiers exposed in debug output or audit exports? |
| `Registration` user–Event association and timestamp | Current registration, capacity and My Registrations | Participant for own records; authorized Organizer oversight | What is the approved retention/deletion policy after an Event? |
| Administrator role-management actions | Privilege assignment | Authorized Administrators, incident reviewers | Who reviews self-grants and role removals? |
| SQL backups, exported diagnostics and student evidence | Recovery, operations and verification | Designated operators/reviewers | Where are copies stored, encrypted and eventually disposed of? |

Write down the reason each field exists. Prefer storing and displaying only what each workflow needs. A current Registration row is not automatically an immutable registration-history record; do not add hidden retention behavior as a side effect of this review. For an unknown retention period or disclosure rule, request a decision from the institution's data/privacy owner.

Define a minimal security-event schema for privileged actions:

```text
occurred_at_utc | actor_user_id | action | target_type | target_id
outcome | request_or_trace_id
```

Representative events are Organizer-role grant/removal, an Administrator's cross-owner cancellation, a foreign-Event registration-roster access, and suspicious failed login activity. Log the **kind of action and stable identifiers**, not the participant list itself, password, submitted login credentials, auth cookies, or connection details. A CEMS log statement can use structured fields rather than assembling a sensitive free-text message:

```csharp
_logger.LogInformation(
	"Security action {Action} by {ActorId} on {TargetType}/{TargetId}: {Outcome}; trace {TraceId}",
	action, actorId, targetType, targetId, outcome, HttpContext.TraceIdentifier);
```

For a concrete `AdminUsersController` exercise, inject `ILogger<AdminUsersController>` through the existing constructor, store it in a `_logger` field, and log a **successful** grant immediately after `AddToRoleAsync` succeeds:

```csharp
_logger.LogInformation(
	"Security action {Action} by {ActorId} on User/{TargetId}: {Outcome}; trace {TraceId}",
	"OrganizerGrant", _userManager.GetUserId(User), user.Id,
	"Succeeded", HttpContext.TraceIdentifier);
```

Apply the same convention to removal and the approved Administrator cancellation action; log a denied request with a safe classification when appropriate. For a denied attempt, capture a safe denial category without disclosing the roster, account existence, or secret values. Event identifiers and user IDs still count as access-controlled operational data; restrict who can query the logs. Retention, tamper resistance, log export, alerts and incident access require an operator-approved policy.

Create a focused **negative-disclosure** check: submit an unauthorized foreign-roster request, a representative privileged role change in isolated test data, and an controlled unexpected error. Inspect the browser response and captured restricted diagnostic messages. The request ID and bounded action metadata should remain useful while raw participant names/emails, passwords, cookies, SQL credentials and technical exception details stay out of user-facing errors and security events. Clean screenshots and paste-only evidence in the traceability record to the same standard.

**Checkpoint:** The data inventory identifies purpose, audience, storage/exposure surfaces, and policy owner. The demonstration security events include limited action metadata, and the redaction check confirms that representative protected values are absent.

## Plan recovery and operational response

A standard operating procedure (SOP) describes a routine task. A runbook gives steps for diagnosing and recovering from a failure. A playbook describes how to respond to a broader incident.

The application can pass all HTTP tests and still fail to serve a campus Event when its database is unavailable or its schema does not match the deployed code. Prepare short procedures that someone other than the original developer can follow. Keep the operational documents under `docs/`, and link them from the repository README.

**A deployment standard operating procedure (SOP)** handles a repeated approved change. Create **`docs/Operations-SOP.md`** with these stages:

| Stage | Operator action | Required handoff information |
| --- | --- | --- |
| Approve | Confirm change owner, reviewer, target, and deployment window | Approval, release commit, artifact SHA-256 |
| Preflight | Confirm SQL target identity, migration state, protected configuration, service principal and recovery point | Configuration/privilege references, backup decision and recovery owner |
| Change | Apply reviewed migration with the deployment principal; promote the approved Release artifact | Ordered steps, command/environment, change record |
| Verify | Check startup, public catalog, Organizer/Participant workflows, role permissions and persisted records | Smoke-test outcomes, schema version, correlation IDs |
| Respond | If promotion fails, decide rollback, redeploy, recovery or escalation | Trigger, responsible operator, preserved evidence and communications |

**An outage or restore runbook** handles a known operational symptom. In **`docs/Recovery-and-Incident-Response.md`**, describe how to diagnose a CEMS HTTP 500, lost SQL connection, migration mismatch, or unavailable Event catalog. Begin with non-destructive checks of health, current artifact, database identity, application/error logs and migration history. Assign the escalation owner; keep diagnosis under the minimum required database privilege. Include an isolated restore sequence authorized by the DBA or host operator, followed by checks of sample Events, current Registrations, Identity accounts/roles, Category relations and `__EFMigrationsHistory`. Restored data must be treated as sensitive data.

**A security incident playbook** guides a response requiring coordination and decisions. In the same document, use a scenario in which an Administrator account unexpectedly grants itself Organizer membership, then accesses a foreign Event roster. Include initial detection, containment and account/session actions, preservation of limited audit metadata, investigation ownership, credential/key response decisions, escalation to the privacy owner, recovery, and post-incident review. Notification and retention decisions follow approved institutional policy; the developer does not invent recipients or deadlines.

A **recovery point objective (RPO)** is the maximum tolerable loss of recent data; a **recovery time objective (RTO)** is the target duration to restore usable service. Record the institution's approved targets or the owner responsible for selecting them. For CEMS, the difference matters because losing current Registration rows can change capacity and participant expectations even when the application restarts normally.

Rehearse one failure scenario in an isolated environment. Where an authorized test database and restore facility are available, create a backup, restore it to a *separate* database, and verify that the restored identity, registration, Event and migration records match the chosen recovery point. In other environments, perform a tabletop in which a student acting as operator explains each step, the responsible person, the input evidence, and the expected result. A release-binary rollback restores application code, not rows removed by a destructive migration.

Finish with a short readiness decision in `docs/Production-Readiness.md`:

| Control | Responsible owner | Evidence/location | Decision or outstanding action |
| --- | --- | --- | --- |
| HTTP/account abuse control | Application maintainer | HTTP tests and policy | Rate budget and account-policy choice |
| Application and SQL privileges | Deployment operator / DBA | Configuration and privilege matrix | Runtime vs migration authority |
| Authentication sessions and key ring | Host security owner | Key/cookie/proxy settings and restart observation | Storage, encryption and recovery |
| Participant information | Data/privacy owner | Data inventory, redaction check | Access and retention policy |
| Database recovery | DBA/backup operator | Restore evidence or tabletop record | Approved RPO/RTO and rehearsal |
| Incident response | Security/operations owner | Playbook and escalation contacts | Privileged identity/roster scenario |

**Checkpoint:** The SOP has an actionable promotion and rollback decision, the runbook identifies the first safe diagnostic and restore steps, and the playbook assigns incident decisions. Preserve the rehearsal record with the target environment, operators, observations and next actions.

## Finalize the inherited README and repository handoff

Lesson 1 established a root `README.md`; update it rather than creating a competing README. Keep it practical and concise. Organize the final handoff around the actual repository layout, installed prerequisites, configuration steps, and commands that students can reproduce:

````markdown
# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application with Identity,
EF Core, SQL Server, project-owned CSS, and an xUnit test project.

## Repository layout

- `Cems.slnx`: solution file
- `src/Cems/`: MVC application
- `tests/Cems.Tests/`: relational and authenticated HTTP tests
- `docs/Project1-Traceability.md`: requirements and acceptance record

## Prerequisites and Development configuration

Record the installed .NET SDK version (`dotnet --info`), target framework,
SQL Server/LocalDB edition and version, and EF Core tools version (`dotnet ef --version`).
Install versions compatible with the project's source and migrations.
From `src/Cems`, initialize user secrets if necessary and configure
`ConnectionStrings:DefaultConnection` to point to an isolated Development database.
Set `SeedAccounts:Organizer:Email`, `SeedAccounts:Organizer:Password`,
`SeedAccounts:Administrator:Email`, and `SeedAccounts:Administrator:Password`
using the Development user-secrets workflow established in Lesson 4.
Document the exact nonsecret configuration steps and keys used by this repository.

## Database and application

From the solution root, in the terminal:

```cmd
cd src\Cems
dotnet ef migrations list
dotnet ef database update
dotnet run
```

After stopping the application with Ctrl+C, return to the solution root:

```cmd
cd ..\..
```

## Automated tests

From the solution root, run:

```cmd
dotnet test .\tests\Cems.Tests\Cems.Tests.csproj
```

## Roles, error handling, and quality checks

Participant access follows account registration; Organizer and Administrator
privileges are assigned through protected administrative/development workflows.
Protected actions enforce server authorization and anti-forgery. The shared Error
page handles unexpected non-Development failures. Follow the project traceability
record for browser, accessibility, security, concurrency, and performance checks.

## Release and deployment

Publish with Release configuration and record the source commit, artifact checksum,
test results, and required host settings in `docs/Project1-Traceability.md`.
Lesson 10 covers the approved host, schema migration, deployment and live verification.

````

Update the README with the actual SDK, `TargetFramework`, EF Core tool versions, SQL Server edition and established user-secrets commands. Preserve useful inherited instructions. Document safe migration prerequisites, browser compatibility and both final-seat verification procedures. Link the Release handoff and the deployment procedures in Lesson 10.

Add links from the root README to **`docs/Production-Readiness.md`**, **`docs/Operations-SOP.md`** and **`docs/Recovery-and-Incident-Response.md`**. The README remains the entry point for installing and running the project; the operational procedures hold the detailed host, security and recovery decisions.

## Prepare a Release artifact and an approved deployment handoff

Building compiles the application; publishing prepares the files needed to run it. A **Release artifact** is the packaged output. A SHA-256 checksum helps you verify that the package has not changed. You will deploy the verified package in Lesson 10.


The SRS requires an approved deployment environment. In this lesson, prepare the application files and document the settings the host will need. You will configure the actual host in Lesson 10. **Release engineering** is the process of turning tested source code into a repeatable, identifiable package ready for delivery.

From the solution root, in the terminal:

```cmd
dotnet publish .\src\Cems\Cems.csproj -c Release -o .\artifacts\CampusEvents-Release
```

**Expected result:** The Release output folder contains application deployment files ready for the approved host. Treat the folder as generated output and exclude it from source-control staging.

The application expects `ConnectionStrings:DefaultConnection`. A typical environment-variable representation is `ConnectionStrings__DefaultConnection`, whose *value* must be supplied through the approved host's protected configuration. Set `ASPNETCORE_ENVIRONMENT=Production` using the provider's documented mechanism, not by committing a new production password or connection string. Provision approved production accounts and privileges through the deployment process.

Before a future production migration, verify the target database, migration history, backup/recovery plan and application compatibility. Lesson 10 provides the deployment and migration procedures. Do not run a production migration in this lesson. Never use `EnsureCreated` or drop and recreate a production database as a shortcut.

**Illustrative release sequence:**

```text
review source and test evidence
    → publish Release artifacts
    → configure the approved host and protected settings
    → verify and apply approved schema changes
    → deploy/start the application
    → perform live browser/HTTP and persistence smoke checks
    → record actual evidence and acceptance status
```

Document the approved host details, database identity verification, migration gate, and startup procedure in the handoff.

Before promoting the release, identify the source commit, compute the SHA-256 digest of the packaged artifact, and complete the deployment SOP's go/no-go review. Confirm distinct runtime and migration SQL identities, protected secrets, HTTPS/proxy behavior, Data Protection key custody, recent backup/recovery status and the designated operator. Attach the control-register reference to the existing SRS traceability row for `AC-012`.

From the solution root, package the published files and compute a digest in the terminal:

```cmd
tar -cf .\artifacts\CampusEvents-Release.tar -C .\artifacts\CampusEvents-Release .
certutil -hashfile .\artifacts\CampusEvents-Release.tar SHA256
```

Record the reported digest in the release SOP and retain the archive in the approved artifact store. A later operator can calculate the digest again and compare it to the approved record.

The deployment sequence becomes:

```text
review code and test evidence → approve artifact and checksum
    → confirm host, identities, secrets and recovery plan
    → apply reviewed migration with deployment authority
    → promote and start CEMS → check TLS/cookies and actor workflows
    → validate persistent data → record operator decision and release state
```

If a required infrastructure authority or recovery approval remains unresolved, record its named owner and planned resolution in the operational control register before the promotion decision.


## Implement GitHub Actions CI

Continuous Integration (CI) automatically checks changes to your repository. A workflow has triggers, jobs and steps. A runner is the computer executing those steps. A quality gate stops the process when a required check fails.

```mermaid
flowchart TD
 A[Commit] --> B[Restore and build]
 B --> C[Regression tests]
 C --> D{All required tests pass?}
 D -->|No| E[Stop and correct failure]
 D -->|Yes| F[Publish and package Release]
 F --> G[Record checksum and hand off to Lesson 10]
```


**Continuous Integration (CI)** automatically builds and tests changes to your repository. A workflow is a YAML file that describes the tasks GitHub Actions executes on a computer called a runner. A job groups related steps; if a required step fails, the job fails. This lesson creates the reusable CI workflow that Lesson 10 will use before deployment.

**Learning outcomes:** Identify workflow triggers, interpret relational test failures, and distinguish a tested Release package from a running application.

### Check the repository and run the baseline locally

From the solution root, verify the inherited structure and run the full suite **before** adding a workflow:

```cmd
dotnet --version
dotnet restore .\Cems.slnx
dotnet build .\Cems.slnx -c Release --no-restore
dotnet test .\tests\Cems.Tests\Cems.Tests.csproj -c Release --no-build
```

The expected solution layout is `Cems.slnx`, `src/Cems/Cems.csproj`, and `tests/Cems.Tests/Cems.Tests.csproj`. The tests create GUID-named **disposable** relational databases; on Windows they use SQL Server LocalDB unless the explicitly approved `CEMS_TEST_SQLSERVER` connection to `master` is configured. **Never** point that variable at a live application database. Record actual passing/failing results rather than claiming that authored tests have run.

### Add the reusable GitHub Actions CI workflow

Create **`.github/workflows/cems-ci.yml`** and paste the complete file below. GitHub YAML indentation must use spaces; do not replace these with tab characters. A pull request to `main` runs the CI job directly; the CD workflow invokes the same CI job after a push to `main`. `workflow_dispatch` permits a manually requested test run.

```yaml
# CEMS Lesson 09: CI quality gate and reusable Release build.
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

      - name: Upload Release artifact
        uses: actions/upload-artifact@v4
        with:
          name: cems-release-${{ github.sha }}
          path: cems-release.zip
          if-no-files-found: error
          retention-days: 14
```

**Why this workflow is intentionally specific to CEMS:** The Windows runner runs real SQL Server LocalDB-backed tests, not an in-memory EF substitute. It checks out the source, installs .NET 11, restores, builds in Release, tests, and produces a ZIP and checksum. Any failed step stops the job; the Release artifact is not uploaded as successful deployment input after a failed test. The test TRX artifact is retained even when a test fails. If LocalDB becomes unavailable on a newer runner image, diagnose or deliberately change the runner instead of skipping the database tests.

### Verify the CI failure gate and release evidence

1. Commit the CI YAML file to a feature branch and open a pull request targeting `main`. In GitHub **Actions**, open **CEMS CI** and inspect restore, build, SQL Server tests, package creation and checksum generation.
2. Where available, configure a branch rule requiring the CI status before merging. Do not merge failing changes.
3. On a disposable feature branch, deliberately make one test assertion fail. Verify CI fails and does not produce a successful Release package. Restore the assertion and confirm CI passes before merging.
4. Download the Release artifact and test results from the successful workflow. Record the workflow URL, source commit, test counts and SHA-256 digest in `docs/Project1-Traceability.md` and `docs/Operations-SOP.md`.

**Security boundary:** CI does not need Azure credentials or production database access. Never commit ZIP files, database files, credentials, tokens or participant data. Lesson 10 adds the separate deployment workflow and OIDC authentication.

**Checkpoint:** You have a tested, identifiable Release package and evidence that failing tests prevent successful publication. No Azure resources need to be created for this lesson.

# Discussion

Use this section to connect the implementations you just completed to the engineering decisions behind them. For each topic, identify the CEMS feature involved, the risk being controlled and the evidence that demonstrates the control.


## Requirements-driven stabilization and bounded change

When feature development ends, changing additional code is not automatically an improvement. The required goal shifts from adding capability to making the existing behavior dependable under realistic use. The approved SRS supplies an **external acceptance boundary**: it distinguishes mandatory behavior, architectural constraints, and optional future enhancements. The accepted Lesson 8 checkpoint supplies an **internal continuity boundary**: it identifies what must remain operational while changes are made.

For example, a student might notice that the public catalog and Administrator oversight both read Events. Replacing their controllers with a large generic repository may seem tidy, but it risks eliminating the different query eligibility and authorization rules. Visitors see only Published upcoming Events; Administrators intentionally see Events across statuses and owners. A narrow query correction preserves those distinctions. The maintenance cost of a proposed refactor includes newly created failure paths, invalidated contracts, and a broader regression scope.

A practical stabilization decision asks: Which requirement is threatened? Which symptom or static defect demonstrates the risk? What is the smallest correction that restores the contract? Which inherited paths might that change affect? The answer may be code, configuration, documentation, or an additional regression case. This **risk-based change control** preserves the approved MVC/Razor and SQL Server architecture while targeting verified engineering needs.

The operational control register answers a related but separate question from SRS acceptance. For example, public pagination meets a specified retrieval contract, while account-form rate limiting mitigates abusive traffic. An operational risk decision can require an additional test or approval without changing `FR-SRH-009` or the ownership rules of an Organizer action.

## Requirements traceability and reproducible evidence

A requirement has several related but distinct representations. `NFR-SEC-001` states that protected operations must be authorized by the server. An `[Authorize]` attribute indicates one implementation mechanism. A protected action that also filters by `OrganizerId` addresses a resource-specific rule. An HTTP test that requests a foreign Event as an ordinary Organizer demonstrates one selected denial path. A deployed browser check confirms that the hosted application exhibits the same denial in its configured environment. Together, these artifacts establish a progressively more complete and reviewable authorization record.

| Evidence level | Engineering question | Representative CEMS observation |
| --- | --- | --- |
| Source/configuration review | Which guards and data paths are implemented? | Controller authorization, form-token filters, bounded query composition. |
| Component/service test | What holds under controlled inputs and database state? | Duplicate Registration and relational constraints. |
| Authenticated HTTP test | How do middleware, identity, routes, and actions interact? | Foreign Organizer request returns an authorized refusal. |
| Browser/manual observation | Can the intended actor complete the workflow? | Keyboard use, validation feedback, retained search criteria. |
| Approved deployment observation | Do the configured host and persistent database support the workflow? | Live login, Registration, restart/persistence, and smoke results. |

A traceability row connects the **requirement**, **implementation artifact**, **procedure**, **observed result**, **execution context**, and **status**. The status communicates which acceptance dimensions the recorded work supports; a reviewer can reproduce the procedure and see precisely which requirement conditions were exercised. Apply the approved acceptance criteria to the complete set of relevant results.

Reproducible evidence records the commit, command or scenario, data volume, clock assumptions, database provider, environment, date, and observed result. Restrict the record to information needed for the claim and redact unnecessary personal data. This makes acceptance decisions auditable and gives a reviewer a clear path to reproduce the stated behavior.

Infrastructure decisions also have evidence: a source review establishes which secret key is requested; a deployed host check identifies the actual secret source; a SQL privilege test shows which operations a runtime principal can perform. Record each observation with its environment, identity and responsible owner so a later operator can repeat the relevant check.

## Failure classification, authorization, and defense in depth

The same application can reject a request without being broken. Consider these outcomes:

| Condition | Correct boundary | Expected result |
| --- | --- | --- |
| Visitor requests a protected capability | Authentication boundary | Login challenge and local return flow when practical |
| Signed-in non-Administrator requests Administrator route | Role authorization | Access Denied, no protected mutation |
| Organizer requests another Organizer's Event | Ownership/resource authorization | Established not-found/denied behavior; no foreign participant disclosure |
| Participant submits a duplicate Registration | Business invariant | Controlled feedback; no second persisted current Registration |
| Request supplies invalid Event fields | Validation boundary | Re-rendered form, useful messages, preserved valid values |
| Unknown Event ID | Resource lookup | HTTP 404 or established not-found page |
| Unexpected application failure | Exception-handling boundary | Generic error response and appropriate server-side diagnostic logging |

These distinctions matter because a broad exception handler should not turn a normal eligibility refusal into a technical 500 response, and a browser-side hidden button must not grant authorization. In CEMS, the effective decision can combine authentication, role, ownership, current Event state, and time. For Organizer oversight, an explicit Administrator-plus-Organizer exception permits an otherwise foreign Event view; ordinary Organizers remain scoped to their own Event IDs. Check the exact SRS allowance rather than generalizing administrator privileges to unrelated workflows.

**Defense in depth** means that separate mechanisms protect separate boundaries: authenticated cookies identify a principal; server-side authorization restricts routes/resources; allowlisted models restrict user-supplied fields; anti-forgery tokens mitigate cross-site request forgery on applicable state-changing forms; and database constraints protect relational integrity even when application pre-checks race. Error pages and production configuration protect information disclosure. These mechanisms complement rather than replace one another. A real security audit verifies both refusal outcomes and unchanged persisted state.

Add deliberate throttling to the failure taxonomy: **HTTP 429** indicates that a request exceeded a policy budget. It is not a password-validation failure, an ownership denial or an unexpected exception. A helpful retry message and an unchanged database state belong to the refusal contract.

### Independent roles are not independent security authorities

Lesson 8 correctly implements the *current-request* rule for the Organizer registration roster:

```text
authenticated AND Organizer AND (Event owner OR Administrator)
```

An Administrator-only principal is refused. An Organizer can view its own Event's roster. A principal with both Organizer and Administrator can use UC-006's explicit **read** exception for a foreign Event. This valid implementation of **independent, composable role privileges** is not the same as an independently enforced *separation of duties*.

Trace the actual classroom application, not an invented vulnerability: `AdminUsersController` is Administrator-protected; its `GrantOrganizer` command accepts an existing user ID and does **not** forbid targeting the acting Administrator. An Administrator-only user denied `/Events/Registrations/{id}` may grant **its own account** Organizer membership using the administrative user-management workflow. After signing in again so the cookie contains updated role claims, that user holds **both roles** and can view the foreign Event's registration names/emails. This is not a bypass of `[Authorize(Roles = RoleNames.Organizer)]`: the request is authorized **after the principal acquires the missing permission**. It limits the stronger privacy guarantee one might otherwise claim.

| Proposed separation control | What it can prevent | Why it may still fail |
| --- | --- | --- |
| Deny self-grant in `GrantOrganizer` | Direct assignment to the acting account | The Administrator could control another account and use its authority, if privileged account creation, promotion, or credentials are also unrestricted |
| Require another Administrator to approve | Unilateral approval by the same account | Another login is not another independent person; the requester may create, promote, reset, or impersonate it |
| Require two independent approvers | One person acting alone when independent identities and authority are enforced | Compromise/collusion remain possible; the requester must not control approver provisioning, roles, or policy |
| Special role manager/Super-Administrator | Keeps privileged grants outside ordinary Administrator powers | Effective only when ordinary Administrators cannot create/promote that role, reset its credentials, or modify the enforcement mechanism |
| External identity governance | Separates application operations from permission administration | The restricted user must also lack authority over the external provider, deployment code, database permissions, and emergency access |

**Root of trust:** An authorization barrier is not independent if the restricted actor can change the policy, create an approver, give an approver a role, reset or impersonate their credentials, deploy replacement authorization code, or directly modify the role database. Production designs therefore restrict and audit **role assignment and account provisioning**, separate application from security administration, protect deployment/DB control, use independent approvals for sensitive elevation when justified, consider MFA and time-bounded elevation, keep tamper-resistant audit records outside the requester’s control, and define controlled emergency-access procedures. A higher trust authority remains; its powers are constrained, distributed and observed, not eliminated. Two-person control reduces unilateral abuse but cannot guarantee against collusion or compromise.

**Short threat-model exercise:** Compare (i) self-grant, (ii) another-admin approval, (iii) two independent approvers, and (iv) an external identity service. For each, identify the actor allowed to create privileged identities, promote Administrators, reset credentials, alter approval policy, deploy code, and write the role tables. Mark an approach ineffective whenever the requester can control all required approvers directly or indirectly. Then explain why this semester's CEMS slice **documents** that limitation but does **not** implement a Super-Administrator, two-person workflow, or a new privilege system: those would require their own approved requirements, infrastructure, and tests.

## Abuse prevention, account policies, and application availability

A login password is a secret to verify; a login request is also a unit of work. Without an abuse boundary, an attacker can repeat guesses, force expensive password hashing, or create large numbers of accounts. Rate limiting places a budget around HTTP requests. Identity lockout can place a separate budget on failures associated with one account. These controls address related but different threats.

An IP-partitioned limiter is easy to explain locally, but several students accessing CEMS through the same campus network may appear to share one outward-facing IP address. A strict limit can refuse legitimate users. Conversely, an attacker using many addresses may avoid any one IP budget. Account-specific throttling introduces other problems: revealing whether an account exists and giving attackers a way to lock out a known student's account. A useful policy considers the login form, account creation, costly catalog filters, administrator mutations, legitimate peak traffic, and the effect of false positives. Apply identity-independent behavior and generic authentication messages where account enumeration would be harmful.

The **429 Too Many Requests** response is an expected HTTP refusal. It is distinct from a validation 400, authorization 403, missing resource 404, or unexpected 500. A user should see clear retry guidance, retain access to ordinary navigation, and be able to continue after the limit replenishes. Controls at the application server protect only traffic reaching that server; a trusted ingress or shared limiter becomes important as instances multiply. Placing a limit in middleware never changes Event ownership or registration capacity rules inside the database.

## Application, deployment, database, and identity authorities

CEMS has multiple kinds of administration that should not be confused. The web application's `Administrator` role can cancel Events and manage Organizer membership. A SQL Server instance administrator controls databases and logins. A deployment operator approves code and schema changes. A security authority may govern who can acquire privileged application roles. A privacy/data owner determines permitted uses and retention of participants' information. One small team can fill several functions, but each function has a different power and accountability requirement.

When the web application connects to SQL Server using `sa`, a fault in request-handling code has access to much more than the needed Event, Identity and Registration operations. Separate runtime and migration principals reduce that exposure: ordinary requests receive the minimum database rights they need, while a controlled migration step receives schema-changing authority only when needed. Removing application self-service access to a sensitive operation is effective only if the same actor cannot recover the privilege through another account, change the relevant security policy, deploy replacement code, or edit the role store directly.

Least privilege has an operational cost. Narrow permissions can expose forgotten EF Core/Identity query paths; a migration login needs controlled availability at release time; and someone must own credential rotation and emergency recovery. Verify these boundaries against the running application and deployed SQL permissions rather than treating role names as proof of their effects.

## Usability, accessibility, and compatibility as system qualities

Functionally correct HTML can still be difficult or impossible to use. In CEMS, a role-aware menu must make the actor's primary available tasks discoverable (`NFR-USA-001`); rejected form submissions must explain what failed and retain valid values (`NFR-USA-002`); destructive actions must communicate consequence before a deliberate POST (`NFR-USA-003`); and Publish/Register/Cancel outcomes must provide understandable feedback (`NFR-USA-004`). These qualities connect the domain action to the user's understanding of the result.

Semantic structure gives the browser and assistive technology information that visual styling alone does not supply. `<label for="...">` or the equivalent Tag Helper connects a form label to an input; meaningful headings reveal page hierarchy; actual buttons and links offer native keyboard behavior. Search and page-size controls should have accessible names, page controls should expose the current-page state understandably, and a keyboard user should be able to follow links, submit forms, and confirm or decline destructive actions with visible focus.

Combine markup review with rendered interaction: use the keyboard to traverse links, forms, pagination, and confirmation controls in at least two current major desktop browsers. At laptop and mobile viewport widths, inspect long labels, tables, navigation, focus visibility, and action controls for operability and horizontal scrolling. Record browser versions, widths, actions, and outcomes.

Security behavior also has a usability contract. A throttled login should announce the retry instruction accessibly, keep ordinary links operable and avoid trapping keyboard users. A legitimate session expiration should lead to a clear login route rather than a confusing protected-form failure. Test these experiences at the same viewport sizes and browsers used for the other CEMS workflows.

## Query efficiency, deterministic retrieval, and performance evidence

The public CEMS catalog has both a **semantic** and a **resource-consumption** contract. Semantically, only Published upcoming Events belong to normal browse results, search and Category filters refine that eligible set, ordering is chronological with a stable ID tie-break, invalid page numbers are normalized, and the selected page size remains 10, 25, or 50. Operationally, `CountAsync()` and the selected `Skip(...).Take(pageSize)` query execute before materialization; this avoids loading the complete matching table into application memory or the browser.

Materialization is the point at which a deferred query is executed and results become concrete objects. Calling `ToListAsync()` before filtering makes the application perform work that belongs in the database, potentially violating `NFR-PER-002`. Applying `Include(...)` deliberately or projecting only necessary fields can also avoid excess round trips and over-fetching. An **N+1** pattern arises when loading N list entries triggers a new related-data query for each entry. It should be diagnosed through actual query behavior, not assumed merely because two or three legitimate queries occur in a Details action.

The two performance requirements examine complementary properties. `NFR-PER-002` concerns database-side filtering, ordering, and bounded page retrieval. The Administrator list now also uses bounded 10/25/50 retrieval under `FR-ADM-003` (a separate all-owner/all-status scope). `NFR-PER-001` specifies approximately two seconds for normal browse and Details pages, up to 500 Events and 2,000 current Registrations, in approved single-user test conditions. Measure repeated requests in that context and record the dataset and method.

A single-user two-second browse check is different from measuring sustained abusive traffic. A bounded Event catalog query protects database consumption, but a flood of paginated requests can still exhaust server capacity. Limit the request rate at an appropriate trusted boundary, watch SQL query count and latency, and avoid using a cached seat total as the final permission to register.

## Static asset delivery and performance trade-offs

Endpoint-based static asset delivery optimizes a different part of the request lifecycle from bounded SQL retrieval or server-side rendering. `MapStaticAssets()` registers build-discovered asset endpoints, while `WithStaticAssets()` exposes the asset collection to MVC endpoints for supported Razor URL resolution. Content-based fingerprinting permits long-lived caching of unchanged versioned assets; compression reduces transferred bytes for eligible resources. Neither mechanism eliminates database work or guarantees a faster dynamic response.

Compare cold and warm browser requests under the same deployed revision and network conditions. A cache hit, a conditional `304 Not Modified` response, and a compressed `200 OK` response represent different delivery outcomes. Inspect actual headers and transfer sizes before attributing an improvement to caching or compression. Keep personalized responses and confidential data outside public static-asset caching policies. These are production performance optimizations that complement, rather than replace, security hardening and the existing SRS performance checks.

## Regression testing and confidence across verification boundaries

Regression testing checks that already accepted behavior survives subsequent change. The CEMS suite has accumulated test cases for catalog eligibility and page boundaries, Identity and authorization, Organizer lifecycle and ownership, Registration eligibility and persistence, transactional capacity, Administrator privileges, and Category constraints. Keep this cumulative coverage rather than reconstructing it during stabilization.

Choose a test boundary according to the behavior under investigation. Relational service tests exercise database uniqueness and duplicate prevention; authenticated HTTP tests exercise cookies, request routing, and authorization responses; browser scenarios exercise usability and task completion. Parameterized methods can produce several discovered test cases. Name the appropriate method, cases, and observed outcomes in the test record.

The final-seat case illustrates complementary concurrency techniques. The inherited automated LocalDB regression exercises competing requests and inspects persisted outcomes; the controlled SQL Server lock gate deliberately holds database locks to expose the blocked-request schedule. Both relate to the existing transactional Event-row coordination (`UPDLOCK/HOLDLOCK`, authoritative count, capacity decision, insert, commit). Their distinct schedules help explain how transactions protect the shared capacity invariant.

A failed test can reveal an application regression, an unsuitable fixture, a stale assertion, or environment configuration. Diagnosing the cause is part of testing; deleting a failing test or changing its expected result without reconciling the SRS weakens evidence. Reliable test conclusions state the exercised conditions, expected assertion, actual outcome, and relevant fixture assumptions.

Threat-oriented regression adds tests for throttled account forms, accidental sensitive-output disclosure, permission denial under the runtime SQL principal, cookie continuity across a supported restart and a rehearsed recovery sequence. Each one probes a different boundary from the inherited final-seat and ownership tests.

## Secrets, cookies, Data Protection, and host trust

A **connection string** may contain a database password, a host name and a database identity; a **Data Protection key ring** protects issued authentication tickets; an **Identity password hash** verifies an entered password. These are separate assets with different compromise consequences and recovery procedures. Storing a password hash correctly does not protect a lost cookie-encryption key, and protecting a SQL password does not stop application log output from exposing registration contact details.

CEMS's development user secrets are convenient for local seed credentials. Production configuration belongs in a restricted hosting secret mechanism with access controls, rotation ownership and a known recovery procedure. A deployment operator should know *where* a secret is provisioned and *who* can rotate it without copying the value into a README, terminal screenshot, or traceability table.

The Identity cookie binds an authenticated browser session to the host's data-protection mechanism. A newly started instance must be able to read tickets issued by the old instance if existing sessions should remain valid. Persistent, appropriately protected keys and a consistent application identity matter on restarts and in a multi-instance topology. Key loss can sign out all users; key disclosure can undermine the confidentiality and integrity of protected payloads. Plan key backup, encryption at rest, access and rotation with the host operator.

HTTPS protects the browser transport connection to the configured termination point. If CEMS sits behind a reverse proxy, forwarding rules determine whether the application recognizes the external scheme and the real client address. Trusting arbitrary forwarded headers can corrupt rate-limit partitions and redirect behavior; ignoring approved forwarded headers can cause HTTPS loops or insecure cookie decisions. Restrict the sources allowed to supply proxy metadata and independently protect the SQL Server network path.

## Release engineering, configuration, and deployment correctness

The release lifecycle has several distinct stages. **Build** compiles; **test** evaluates selected claims; **publish** assembles artifacts for hosting; **configure** supplies environment-specific settings and secrets; **migrate** brings a target relational schema into a compatible state; **deploy/start** makes the application execute on the approved host; and **smoke-test** observes essential workflows there. Each stage has a defined output and a corresponding approval or operational handoff.

In CEMS, Development accounts and local SQL Server settings are not production credentials. The approved host must supply its own protected `DefaultConnection`, environment designation, and operational procedure. Migration history is the schema authority. A safe database update targets a verified database with reviewed migrations and backup/recovery preparation. The deployed application's schema and application version must agree, and the runtime needs the host's correct configuration and available dependencies.

These practices transfer to other stacks: the risk lies not in a particular CLI command but in promoting a build across trust and data boundaries. For optional approaches to artifact promotion and rollback, see [Release strategies and delivery automation](#release-strategies-and-delivery-automation). For deeper production schema changes, see [Production schema evolution and data recovery](#production-schema-evolution-and-data-recovery).

Promotion is a controlled operation, not a side effect of `dotnet publish`. The approved artifact, migration identity, target database, rollback trigger and recovery owner should be clear before the application is started. A failed migration deserves an explicit stop decision so an operator does not convert an ordinary release into a data-restoration incident.

## Sensitive-data lifecycle and accountable security events

A Registration connects a person to an Event. Its existence, timestamp, associated user, and the user's display name or email serve a legitimate CEMS purpose, but that purpose does not authorize unrestricted copying. The authorized Organizer roster is a deliberately narrow projection. A database backup, troubleshooting screenshot or support export containing the same records may reach a wider audience than the intended roster page. Review each new exposure surface independently.

Data minimization asks what must be collected and presented to complete a workflow. Retention asks when the record or copy should cease to exist; the answer depends on the institution's operational and privacy decisions. Access control for the active CEMS website does not automatically govern a file exported from SQL Server or inserted into a test report. The same care applies to backup encryption, log access and the treatment of incidental personal data in issue screenshots.

A **security-event log** and a **business record** answer different questions. HTTP middleware logging answers a third question—what request received which response—without substituting for a trusted actor/action audit record. `Registration` represents an active association used for capacity. An event such as “Administrator granted Organizer membership” records a security-relevant action and its actor, target, time and outcome. Capturing a complete participant roster in that event would expose data without helping a reviewer determine who performed the grant. Structured identifiers, restricted access, correlation IDs, clear retention and tamper controls make security records useful without turning them into an uncontrolled personal-data store.

## Recovery, operational procedures, and incident decision-making

An SOP, runbook and playbook each translate engineering knowledge into a different kind of repeatable action. A **deployment SOP** governs a planned change; it names the approver, target, artifact, migration gate, smoke checks and rollback decision. A **runbook** guides diagnosis and restoration after a known symptom, such as a SQL Server outage. An **incident playbook** coordinates decisions among security, infrastructure and privacy authorities when an account compromise or roster disclosure is suspected. It includes who acts, what evidence to preserve, what access to contain and how service resumes.

The distinction matters when a CEMS deployment passes its smoke test but a later outage destroys recent registrations. A backup file alone does not demonstrate that the database can be restored within the institution's recovery target. Restore rehearsals, known database identity, migration compatibility, and validation of Identity/Events/Registrations provide a practical basis for recovery. **RPO** measures tolerated data loss; **RTO** measures tolerated restoration time. A code rollback may restore application behavior while leaving a failed destructive schema change unresolved.

Incident containment also involves judgment. Revoking an Administrator's role or invalidating sessions may stop further roster access, but the operator must preserve appropriate logs and coordinate with the person authorized to determine whether notifications are required. An application developer should have an escalation path rather than invent institutional privacy policy during an incident.

## Dependency stewardship and secure release provenance

A release contains more than source files authored by the team. It includes frameworks, transitive NuGet packages, generated assemblies, migrations and deployment configuration. A dependency advisory identifies a reported problem in a particular component/version; the engineering response depends on severity, exposure through CEMS, available fixed versions, compatibility and the urgency of release. Upgrading blindly can introduce a regression; ignoring the advisory without assessment leaves an untracked risk.

A reviewed release records a source commit and the exact digest of the deployment artifact. This supports change approval, incident investigation and reproducibility: operators can identify which bytes were promoted, whether the intended EF Core migrations accompanied them, and which tests evaluated that revision. Hashes identify content; they do not by themselves prove who built it. Signed provenance, reproducible builds, software bills of materials and CI quality gates extend that chain of accountability when the organization needs stronger assurance.

## End-to-end architectural reasoning and technical defense

A defensible full-stack explanation follows one request and identifies who owns each decision. For example, a Visitor's search request enters ASP.NET Core routing, reaches the public MVC action, composes a filtered SQL Server query through EF Core, receives bounded Event rows, builds a view-specific model, and returns server-rendered Razor HTML. The browser navigates through ordinary links. A Participant's Registration POST adds the authenticated identity, anti-forgery validation, server-owned decision inputs, temporal eligibility, transactional capacity enforcement, and a confirmation or controlled refusal.

```text
browser request
    → middleware and endpoint routing
    → authentication/authorization boundary
    → action input and current-state checks
    → established service/EF Core data access boundary
    → SQL Server constraints and transactions
    → View Model / Razor or controlled redirect/error
    → browser response and separately recorded evidence
```

For a public read, the MVC action applies eligibility and paging before Razor renders the response. For Registration, the established service owns the SQL Server transaction and capacity decision. Explain each boundary by naming its responsibility, the requirement it supports, and the effect of a missing or misplaced guard. Then connect the observed result to the intended contract. The same reasoning transfers to Project 2, where browser and server responsibilities are distributed differently.

In a technical defense, trace a request from browser to Identity cookie, controller action, SQL principal, persisted data and diagnostic event. Explain which layer enforces access, how a concurrent write is synchronized, where throttling occurs, and who is authorized to change the infrastructure or recover the database. Use the SOP and incident playbook to explain the decision path when normal controls fail.

# Verification and Validation

Verification checks whether implementation and integrated behavior meet their contracts; validation checks whether the observed application satisfies the required workflows and intended use. Perform the following on the inherited solution plus the bounded Lesson 9 changes. Keep local, test-database, controlled, and deployed environments identified separately. Record failures as failures rather than changing an expectation to produce a passing report.

## Automated

**Negative testing** checks invalid or prohibited operations. **Test isolation** keeps test records and changes separate from valuable data and other tests. Record the expected response and persisted state, not just whether a test passed.


A regression test checks that previously working behavior still works after a change. Use the existing tests and add focused checks for the changes in this lesson.

Begin with the actual inherited xUnit test project at `tests/Cems.Tests/`. It uses isolated SQL Server relational fixtures and authenticated ASP.NET Core HTTP hosting for appropriate scenarios. Keep relational tests on their inherited SQL Server fixtures, preserve the final-seat transaction design, and include negative-path assertions. The inventory names inherited authored methods and states the parameterized cases defined in their `[InlineData]` attributes. Compare these source-authored cases with the test runner’s discovered cases.

| Test / case | Behavior or boundary | Expected assertion / evidence |
| --- | --- | --- |
| Inherited `Index_Pagination_UsesAllowedSizesAndStablePageBoundaries` (3 parameterized cases) | Allowed 10/25/50 page sizes, deterministic ordering, and first/last page boundaries | Correct totals, page state, selected size, item counts, and tie-breaking order. |
| Inherited `Index_PageNumber_NormalizesAgainstFilteredMatches` (4 parameterized cases) | Missing, zero, negative, and beyond-last page with active search and Category filters | Filtered count and total pages remain correct; current page and returned rows reflect the normalized request. |
| Inherited `Index_NoPublicMatches_NormalizesPageAndReturnsEmptyState` (1 fact case) | Filter finds no public matches and requests a page beyond the available range | Empty result, zero total records/pages, normalized current page 1, selected page size 10, and HTTP 200. |
| Inherited `Index_HandlesMalformedQueryThroughHttp` (3 parameterized cases) | Malformed page/page-size query reaches an HTTP response | Each data case yields its specified status and the corresponding expected rendered outcome. |
| Inherited `Anonymous_ParticipantRequest_RedirectsToLoginWithLocalReturnUrl` | Authentication challenge and local return destination | Anonymous protected request redirects to Login with safe local return target. |
| Inherited `AuthenticatedParticipant_RoleProtectedProbe_IsDenied` | Insufficient role even with authenticated cookie | Protected route refuses access; no privileged data. |
| Inherited `SameUser_CannotRegisterTwice`, `DraftEvent_IsUnavailable`, and `CancelledEvent_IsUnavailable` | Registration uniqueness and eligibility | Duplicate/ineligible attempts create no additional current Registration. |
| Inherited `CompetingRequests_ForLastSeat_OnlyOnePersists` | Coordinated final-seat attempt on SQL Server fixture | One successful Registration, one controlled full result, persisted count no greater than capacity. |
| Inherited `RegisterAndCapacityEdit_CompetingPostsPreserveInvariant` (1 `[Fact]` case) and `RegisterAndCapacityEdit_OrderedWritesPreserveInvariant` (2 parameterized cases) | Concurrent Registration/Capacity edits and both sequential operation orders | Persisted state respects capacity after competing or ordered operations. |
| Inherited `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced` | Owner, foreign Organizer, and Organizer+Administrator exception | Correct authorized projection, foreign refusal, explicit dual-role exception. |
| Inherited `RegistrationLinks_ReflectIndependentRolesAndOwnerScope` | Rendered links for Organizer-only, Administrator-only, dual-role, and direct access | Links align with destination permission for each role; no participant disclosure on refusal. |
| Inherited `AdminEvents_EmptyAndFirstPageBoundaries_AreExplicit` (four theory cases) | 0/1/10/11 Event page boundaries | Correct empty state and pagination links. |
| Inherited `AdminEvents_PaginatesAcrossAllOwnersAndStatuses_WithStablePageState` | 57 mixed-owner/status rows, three page sizes, invalid input, cancellation redirect | Bounded, ordered results and preserved navigation state. |
| Inherited `SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData` (three theory cases) | Empty, partial, and existing sample development databases | Five stable seed Event rows without duplication or overwriting existing samples. |
| Inherited `AdminRoutes_RequireAdministrator` (four parameterized cases) | Authenticated Participant requests `/Admin`, `/Admin/Events`, `/AdminUsers`, and `/AdminCategories` | Each authenticated Participant request redirects to `/Account/AccessDenied`. |
| Inherited `AdminCancel_FuturePublishedOtherOwnersEvent_RetainsOrganizerId` | Cross-owner administrative cancellation | Eligible Event becomes Cancelled and keeps its original `OrganizerId`. |
| Inherited `AdminCancel_MissingAntiforgeryTokenIsRejected` | POST without anti-forgery token | HTTP 400 and unchanged persistent Event state. |
| Inherited `OrganizerRole_GrantAndRemoveChangeMembershipOnly` | Narrowly scoped privilege update | Organizer membership changes; identity and unrelated roles remain unchanged. |
| Inherited `CategoryDatabase_UniqueIndexRejectsCaseVariants` and `CategoryDelete_ReferencedRefusedAndUnusedSucceeds` | Database uniqueness and foreign-key deletion restriction | Case-insensitive duplicate refused; referenced Category/Events retained; unused Category removable. |

### Establish the test environment and discover the actual suite

The inherited SQL Server tests use disposable, isolated data and may require LocalDB or the approved SQL Server test setup. Confirm that the configured test database is *not* a Development or deployment database containing valuable records. Preserve any fixture-specific environment variables, fixed-clock handling, and connection assumptions documented by Lessons 2–8. Close test-host sessions when no longer in use.

From the solution root, in the terminal:

```cmd
dotnet restore .\Cems.slnx
dotnet build .\Cems.slnx --no-restore
dotnet test .\tests\Cems.Tests\Cems.Tests.csproj --list-tests
dotnet test .\tests\Cems.Tests\Cems.Tests.csproj --no-restore
```

**Expected behavior:** The test runner discovers and executes the inherited fixtures. Record **discovered cases**, **executed cases**, **passed/failed/skipped cases**, and the command outcome from the terminal. Each `[InlineData]` theory case contributes a separate discovered case; retain the authored-method count only when separately relevant.

If a failure occurs, determine whether it is a real application regression, incorrect test data/clock, unavailable SQL Server instance, an unsafe or mismatched database connection, or an outdated test assumption. Inspect the failing assertion and relevant logs without leaking credentials. Rerun the focused case after a justified correction, then rerun the entire project. Preserve the failing-result record until the new actual result supersedes it.

### Retain the controlled last-seat evidence boundary

Use the automated LocalDB competing-request regression to evaluate selected competing outcomes and the final persisted count. For the distinct controlled SQL Server lock-gate exercise from Lesson 7, retain its original date, environment, test Event, blocked/released requests, and final count when available. Execute any additional contention demonstration only within the approved isolated test environment; record `NOT EXECUTED` if that separate procedure has not run.

### Verify controlled cross-workflow interleavings

Create focused SQL Server relational tests **in addition to** the inherited last-seat/capacity coverage. Test the actual Lesson 9 code, not just the example pseudocode. A bare `Task.WhenAll` plus assertions is insufficient evidence that a particular lock order occurred; use two separately scoped `ApplicationDbContext` instances/connections, a fixed `TimeProvider`, explicit synchronization gates/hooks around the Event-lock acquisition, and an isolated migrated SQL Server database. If a manual SQL lock gate is used, record the holder transaction, the blocked request, observed block/unblock state, and the released request's persisted outcome. Set a bounded test timeout and always release/rollback in `finally` so a failing test cannot leave locks held.

For each paired operation, run **both orders** (A holds the Event row lock first, then B; reverse the roles) and assert each response **and a fresh committed database read**:

| Concurrent pair | Schedule to force | Required persisted invariant |
| --- | --- | --- |
| Edit changes start / Publish Draft | Edit first vs Publish first | Publish occurs only when locked authoritative Draft/start permits it; no stale publication |
| Edit changes start / Organizer Cancel | Edit first vs Cancel first | Cancel occurs only when Published and not started; original owner retained |
| Edit changes start / Administrator CancelEvent | Edit first vs Admin Cancel first | Same lifecycle rule; Admin route role stays Administrator-only; list page state retained |
| Edit changes start / participant Registration Cancel | Edit first vs Registration Cancel first | The cancellation checks its current owned Registration and locked Event start; a rejected request leaves row present |
| Register vs eligible lifecycle status change | Register first vs cancellation first | New registration only while future Published; final count does not exceed capacity or duplicate a user |

**Suggested synchronization arrangement:** (1) context A starts a transaction and acquires the target Event lock; (2) test signals context B at a deterministic just-before-lock gate, then verifies B attempts the Event-lock query and remains blocked (through a controlled hook/SQL Server lock observation, not elapsed-time guessing); (3) A changes the Event or commits a no-op lock release; (4) release A and await B; (5) verify both HTTP/command outcomes and persisted Event fields/registration rows through a third context. Repeat with B obtaining the lock first. A missing lock observation is recorded as **INCONCLUSIVE** with the diagnostic step required to complete the schedule.

Capture the test database identity, connection isolation, fixed clock/zone, synchronization point, timeout, state before/after, and observed results. Explain that these tests cover selected interleavings, **not** every possible schedule or proof of linearizability across all code paths. Existing Category FK/unique-index tests and final-seat checks must continue to pass.
### Verify account-request limits and authentication behavior

Add HTTP integration tests around the two account-form POST endpoints. Use a fresh test host with the Lesson 9 limiter enabled, a deliberately short test-specific window, and isolated fixture data. Retrieve and submit a valid anti-forgery token; an invalid token would exercise HTTP 400 rather than rate limiting. A useful four-stage test makes the contract visible:

| Stage | Request | Expected observation |
| --- | --- | --- |
| Initial request | Allowed Login POST from a chosen test partition | Existing sign-in result; no HTTP 429 |
| Budget exhausted | Additional POSTs from the same partition | HTTP 429, safe retry message and retry metadata |
| Rejected create | Account-registration POST while that route's budget is exhausted | HTTP 429; target Identity user row absent |
| Window replenished | Valid POST after the test window or in a fresh partition | Normal form behavior restored |

Repeat with a second partition to check that one address does not automatically consume another address's quota; discuss the separate shared-NAT case. Check the resolved middleware policy is applied to `AccountController.Login` and `AccountController.Register`, not accidentally to `RegistrationsController.Register`. Review the Identity `lockoutOnFailure` argument and document the resulting login behavior. Use test-host configuration rather than long sleep loops to control limiter state.

### Verify production-safe HTTP request diagnostics

Using a fresh isolated test host, enable the `Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware` category at `Information` and capture its entries through a test `ILoggerProvider` or other restricted fixture sink. Assert the selected method/path/status/duration fields for a normal GET, an account POST rejected with **429**, and a controlled fault handled with **500** in non-Development. Use the existing rate-limiter and error-handler scenarios rather than changing their contracts or adding a production fault route. Account POSTs must carry a valid anti-forgery token so the 429 assertion tests the limiter, not an unrelated HTTP 400. Where the test client follows redirects, inspect the intended response rather than assuming every successful account POST returns HTTP 200.

Submit distinctive fictional password, cookie, anti-forgery-token, query-string and roster values and assert that **none** appear in the captured HTTP logging output; verify separately that path values do not expose sensitive route segments. Ensure no request or response bodies/headers are enabled. Record the enabled field set, environment, category, evidence sink, observed statuses and negative-disclosure result as `OPS-HTTP-LOG`. A missing log entry is not proof of redaction: first confirm logging was enabled and at least one expected entry was captured.

### Verify safe security-event and information boundaries

Use test-only identities and fictional roster records. Capture restricted server logs for (a) an ordinary Organizer requesting a foreign Event roster, (b) an Administrator granting Organizer membership, and (c) a controlled unexpected application fault. Assert the correct HTTP result and unchanged protected state for refusal paths. Review structured action/actor/target/outcome/correlation fields, and assert that sample passwords, cookie values, connection details, participant email addresses and a complete roster never appear in generic browser errors or security-event text.

Where privileged actions have added audit metadata, test successful and rejected actions separately so a denied attempt is never logged as a completed grant or cancellation. Verify that the log record identifies the **server-resolved principal**, not an untrusted actor ID from the POST body.

### Record dependency and release-input evidence

Run the SDK-compatible vulnerability audit for both projects after restoring packages from the configured sources. Record the installed SDK, feed availability, direct and transitive package versions, advisory IDs and severities, decisions and re-test outcomes. Check that the produced Release artifact corresponds to the reviewed commit and capture its SHA-256 hash. Include the package/release record with the traceability evidence rather than attaching a raw log containing configuration secrets.


## Manual

Work in two phases: verify local hardening and regression behavior using disposable records, then evaluate user experience and performance in the specified test environments. Live deployment verification belongs to Lesson 10. For each scenario, record the actor, database, clock, inputs, expected outcome, actual result and evidence reference. Use the scenario matrices and setup procedures below.

### Local hardening and regression

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Generic unexpected-error response | Disposable local non-Development run with verified local SQL connection; inject then remove a temporary `HomeController.Index()` fault, and test `/Home/Error` directly. | HTTP 500 for actual fault **and direct Error route**; generic error page without diagnostic leakage; cleaned source and rebuilt solution. |
| Public catalog eligibility | Visitor; seeded future Published, Draft, and Cancelled Events. Open `/Events`. | Only Published upcoming Events in normal browse; chronological ordering with tie-break; screenshot and known record IDs. |
| Search, filter, and bounded pagination | Enough matching Events for multiple pages; search title/location, select Category, choose 10/25/50, navigate First/Previous/Next/Last. | Criteria and size retained, current page/total indicated, no duplicates or unexpectedly loaded full result set; URLs and request/query evidence. |
| Invalid/out-of-range page and no-results | Request malformed, zero, negative, beyond-last pages and no-match filters. | First/last normalization as SRS §11 specifies, no-results message without page links, criteria preserved; captured paths and page state. |
| Published and Cancelled Details | Open future Published Event and known Cancelled direct URL. | Details include required data/availability; Cancelled record remains visible by direct link and unavailable for registration. |
| Visitor authentication transition | Open Participant route anonymously, authenticate, then logout via protected form. | Login flow with local return when practical; signed-out user cannot reuse protected route; response/redirect trace. |
| Participant Registration and duplicate | Participant on eligible future Published Event with available seat; register, then repeat. | First Registration persists and confirms; duplicate refused with feedback and no extra row. |
| Participant cancellation and persistence | Cancel own future Registration, refresh and revisit; optionally restart/redeploy through approved process. | Registration removed from current count; results persist after refresh and supported restart; before/after rows. |
| Last-seat and capacity guard | Use isolated controlled test data; normal full-event submission and any separately authorized concurrency demonstration. | Controlled full result, no capacity oversubscription; database count, environment, exact test method recorded. |
| Organizer ownership and lifecycle | Two Organizers owning distinct Events; create/edit Draft, Publish, edit Published, Cancel, delete eligible Draft. | Status/owner remain consistent with rules; direct foreign-ID request refused and no protected mutation. |
| Organizer Registration oversight | Owner reads list; foreign Organizer requests same Event ID; dual-role Organizer+Administrator requests it. | Owner/dual-role exception see correct names/counts; ordinary foreign Organizer receives established refusal; no data leakage. |
| Administrator access, authority, and Event cancellation | Anonymous Visitor and Participant attempt admin URLs; Administrator opens the same routes, lists multi-owner Events, and cancels another owner's future Published Event. | Visitor challenged for login, Participant redirected to Access Denied, Administrator access succeeds; eligible Event Cancelled with original `OrganizerId`; request/SQL evidence. |
| Organizer role grant/removal | Administrator changes `Organizer` membership of existing account; target signs out and in after each. | Fresh login reflects role; unrelated roles/account ID and prior Event owner keys preserved. |
| Category uniqueness and deletion | Administrator attempts case-variant Category name, edit of own unchanged name, in-use deletion, and unused deletion. | Correct validation/uniqueness; referenced Category and Events persist; unused Category may be deleted. |
| Form feedback and protected POSTs | Invalid Event form, capacity below active count, missing anti-forgery token on a safe test POST. | Understandable messages, valid values retained, missing token rejected, persisted rows unchanged. |


| Account POST request budget | Submit a permitted login/account-create POST with anti-forgery, then exhaust the test-specific policy and retry after replenishment. | Allowed request follows normal Identity response; refusal is HTTP 429 with retry guidance; rejected account creation writes no user row. |
| HTTP metadata logging and redaction | On an isolated host with the middleware logging category enabled, capture a public GET, a 429 account POST and a handled 500 fault; inspect restricted output using fictional secrets. | Method, path, final status and duration appear; request/response bodies, headers, cookies, tokens, query values and roster content do not; record sanitized evidence. |
| Identity lockout and account-policy review | Inspect `PasswordSignInAsync` parameters and Identity options; exercise a bounded invalid-login path. | Generic login feedback and documented lockout behavior; no account enumeration through response detail. |
| Dependency and tracked-input review | Run SDK-supported NuGet advisory listing and inspect tracked configuration/export files. | Findings and remediation decisions recorded; secrets, database dumps and roster exports absent from tracked evidence. |
| Restricted log and data review | Use fictional users for a denied roster request, role grant and controlled unexpected error; inspect diagnostics. | Only bounded actor/action/trace metadata where intended; no credentials, cookies or participant roster bodies. |
| Isolated database-outage handling | Interrupt test SQL availability in a disposable non-Development instance; invoke a database-backed view. | Generic browser fault response, restricted correlation metadata and recovery runbook route. |

### Accessibility, compatibility, and performance

| Scenario | Prerequisites, inputs, and steps | Expected result and evidence |
| --- | --- | --- |
| Navigation and keyboard access | Visitor/Participant/Organizer/Administrator; use Tab, Shift+Tab, Enter, Space through navigation, forms, pagination, and confirmations. | All core tasks possible without mouse-only interaction; meaningful labels, headings, page state, visible focus, operable controls. |
| Responsive and browser coverage | Two current major desktop browsers; representative common mobile and laptop widths. | Core page content usable without horizontal scrolling; record browser versions, widths, and representative screenshot evidence. |
| Requirement-level performance | Up to 500 Events and 2,000 current Registrations; approved single-user test environment. Time normal browse and Details with approved tool over repeated requests. | Approximate two-second target evaluated using actual durations, data volume, method, and context; mark pending when unavailable. |

### Deployment and persistence handoff

Record the local persistence results, Release artifact and required host configuration. Leave the live URL, production schema check and deployed smoke-test results pending for Lesson 10. Do not mark `AC-012` as met based on a local run or successful CI alone.

### Production security and operational readiness review

Perform the following checks only in a suitable isolated environment. Where a row requires the actual production host, record `PENDING — LESSON 10` and carry the check forward. Do not deploy CEMS for this lesson.


Review the following controls as a preparation checklist. Perform applicable checks locally using disposable credentials and an isolated database. Carry host-dependent checks forward to Lesson 10 and record them as NOT EXECUTED until observed. Record evidence and unresolved decisions in `docs/Production-Readiness.md`.

| Scenario | Procedure | Expected observation or decision |
| --- | --- | --- |
| HTTPS, cookie and proxy settings | Inspect the deployed response, scheme forwarding, `Secure`/`HttpOnly`/`SameSite` cookie attributes, and trusted-proxy configuration | Browser transport and session settings match the approved host's policy; no client-controlled forwarded-address trust |
| Authentication ticket after restart | Sign in, perform an approved restart, and access a protected view with the existing cookie | Expected continuity according to the key-ring/session policy; investigate unexpected sign-out or invalid tickets |
| Browser response headers | Inspect CSP/frame protection, `X-Content-Type-Options`, referrer exposure and HSTS in the approved HTTPS response | Header policy fits Razor forms and static assets; security headers do not disrupt core navigation |
| HTTP request diagnostics | Inspect metadata-only middleware configuration and approved sink; if enabled on the host, verify safe status/duration entries and access restrictions | No credential/body disclosure; field selection, retention and sink ownership documented, or explicit pending host decision |
| SQL Server runtime privilege | Connect with a safe test identity matching the runtime role, exercise authorized CEMS operations, and test a prohibited schema/instance action | Runtime queries succeed; administrative or migration operations are refused |
| Deployment migration authority | Inspect the approved migration step and actor; compare permissions with runtime identity | Migration identity is distinct and available only through the controlled release path |
| SQL outage | In an isolated host, interrupt the test SQL connection and request a normal page | Generic non-Development error, useful restricted correlation, and an incident runbook path |
| Recovery | Restore an authorized isolated backup to a separate database and inspect Events, Registrations, Identity, Category and migration records | Data at the chosen recovery point is usable and relationally consistent |
| Privileged identity incident | Walk through an Administrator self-grant followed by foreign roster access | Named containment owner, metadata preservation, session/credential decision, privacy escalation, restoration of controlled access |
| Vulnerability and sensitive-data review | Examine package-audit record, security-event samples, browser errors and stored evidence | Findings have decisions; no credential, cookie or roster-body disclosure in operational evidence |

For the restore case, capture the database identity, backup point, restore target and read-back queries. For a tabletop, capture which operator would run each step, the approval required, and any unanswered dependency. Compare deployment SOP, outage runbook and incident playbook: an operator should be able to locate the appropriate procedure directly from the observed situation.

### Verify the production-safe unexpected-error boundary

Use a disposable local application run and an isolated local SQL Server database. **Before introducing a temporary fault or starting the application**, inspect machine/user environment settings and choose a connection string that explicitly targets a disposable *local* database. Confirm that the connection points to this database and that the run has no production credentials, sensitive seed accounts, or production deployment URL. The following example uses LocalDB when installed; substitute an equally isolated local SQL Server test connection if appropriate:

```cmd
set "ConnectionStrings__DefaultConnection=Server=(localdb)\MSSQLLocalDB;Database=CemsL9Err;Trusted_Connection=True"
```

In the local working copy, temporarily add the following statement at the start of `HomeController.Index()` so the Home request triggers an unexpected exception without writing data:

```csharp
// Temporary fault for a disposable local run.
throw new InvalidOperationException("Temporary Lesson 9 fault for verification");
```

Start from the solution root in a local terminal, explicitly selecting the non-Development environment and bypassing launch profiles. Confirm that the connection string still names the disposable local database:

```cmd
set "ConnectionStrings__DefaultConnection=Server=(localdb)\MSSQLLocalDB;Database=CemsL9Err;Trusted_Connection=True"
set ASPNETCORE_ENVIRONMENT=Production
set DOTNET_ENVIRONMENT=Production
dotnet run --project .\src\Cems\Cems.csproj --no-launch-profile
```

Request the Home page at the displayed local URL. In browser developer tools or an approved HTTP client, inspect the **HTTP 500** response, neutral heading, recovery link, and absence of exception text, stack details, SQL, paths, and connection information. Observe normal Access Denied and form-validation behavior through separate safe requests.

Stop the local process, remove the temporary throw, and clear the environment variables in every terminal where they were set. Then rebuild and inspect the controller diff from the solution root:

```cmd
set ASPNETCORE_ENVIRONMENT=
set DOTNET_ENVIRONMENT=
set ConnectionStrings__DefaultConnection=
dotnet build .\Cems.slnx
git diff -- src/Cems/Controllers/HomeController.cs
```

Confirm the source contains no temporary fault and inspect the staged diff before committing or publishing. Record the execution date, safe local environment, response status/content, and cleanup result in the traceability file.

### Review usability, accessibility, and browser compatibility

Move through the matrix as a user rather than a source-code reader. Check primary links in each actor's navigation, a meaningful page heading, associated labels for every sampled form control, visible validation summaries/field messages, and keyboard-usable confirmation forms. Confirm that destructive actions occur only after a deliberate POST, not on GET or ordinary navigation. Check the page's current-number/total state and navigation for the chosen page size. Inspect longer content and administration tables at representative narrow widths; confirm neither content nor required action controls become unreachable.

For `NFR-COM-001`, record **at least two major desktop browsers** and the actual versions used. For `NFR-COM-002`, record the approximate tested viewport widths and whether normal content requires horizontal scrolling. Exercise both selected browsers independently as well as the representative viewport widths.

> **Screenshot placeholder — public pagination and preserved criteria**
>
> **Illustration needed:** Browser catalog with selected Category and search input, page size 25, current/total page state, and a Last/Previous navigation example.
>
> **Expected visible result:** Preserved criteria, readable paging state and visible keyboard focus on an available navigation control.
>
> **Application state:** Development or approved deployment seeded with sufficient matching Published future Events; selected page size 25.
>
> ![Expected public Event catalog with preserved filter, page size, and accessible paging controls](images/lesson-09/pagination-state.png)

### Measure the performance contract in its specified context

`NFR-PER-001` specifies an approximate two-second target under the approved scale and environment. Use the approved dataset and method. Record the relevant Event and current Registration counts, single-user condition, environment, browser/tool version, URL, repeated durations, and any warm-up or server startup effect. Treat browse and Details as separate measurements. Compare observed typical results against **approximately two seconds**; do not rewrite the SRS target into a different percentile or guarantee.

| Measurement context | Actual value |
| --- | --- |
| Approved environment and date | Windows LocalDB disposable Development database, 2026-12-10 |
| Event/current Registration counts | 500 published upcoming Events; 2,000 current Registrations |
| Browser or timing instrument | Windows curl 8.9.1 against .NET 10.0.404 app |
| Browse URL and repeated request durations | `http://127.0.0.1:5156/Events?pageSize=50`: 200 for all 10 requests: 0.009341, 0.008585, 0.007283, 0.007107, 0.007356, 0.007333, 0.007670, 0.007044, 0.007001, 0.007232 seconds (average 0.008) |
| Details URL and repeated request durations | `http://127.0.0.1:5156/Events/Details/6`: 200 for all 10 requests: 0.004996, 0.004423, 0.004358, 0.004702, 0.004437, 0.005010, 0.004543, 0.004667, 0.004538, 0.004986 seconds (average 0.005) |
| Interpretation, caveats, and evidence location | Both routes completed far below approximately two seconds under isolated single-user Development conditions. Recorded in `docs/Project1-Traceability.md`; this is not production performance evidence. |

Record the query-composition review under `NFR-PER-002` and the measured durations, dataset, and environment under `NFR-PER-001`.

### Verify the Release handoff

Confirm the successful CI run, source commit, Release package and checksum. A checksum is a value calculated from the file contents; matching SHA-256 values help confirm that the package has not changed. Record the local actor-workflow and persistence evidence, and list any unresolved configuration or recovery decisions. In Lesson 10, use this record to deploy CEMS, verify the live workflows and prepare the midterm demonstration.

## SRS traceability matrix update with evidence

Reconcile the complete project state against the approved SRS. Preserve prior valid Lesson 1–8 evidence with its true source/date; append this lesson's observed results as separate records. Use the matrix as the working template, updating each row with its executed procedure, environment, result, and justified status.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-001`, `FR-SRH-001`–`FR-SRH-009`, `AC-001` | Public `EventsController`, `EventSearchViewModel`, Index/Details Razor, SQL query | Inherited catalog tests; final filter, 10/25/50, boundary and deployed checks: NOT EXECUTED in Lesson 9 | PARTIAL | Reconcile existing observed tests and live browse evidence; do not replace paging with fixed ten rows. |
| `UC-002`, `FR-ACC-001`–`FR-ACC-007`, `AC-002` | Identity controllers, login/registration/Logout, cookie configuration | Inherited Identity HTTP tests; actual cumulative run and deployed login: NOT EXECUTED | PARTIAL | Use generic invalid-login messages and local return behavior. |
| `UC-005`, `FR-EVT-001`–`FR-EVT-011`, `BR-EVT-001`–`BR-EVT-010`, `AC-003` | Event forms, owner-scoped actions, lifecycle transitions | Inherited lifecycle tests; local browser scenarios: NOT EXECUTED; deployment deferred to Lesson 10 | PARTIAL | Preserve eligible Edit, Publish, Cancel, Draft delete, and time rules. |
| `UC-003`, `UC-004`, `FR-REG-001`–`FR-REG-008`, `AC-004` | Registration service/controller, My Registrations | Inherited service/HTTP tests; final refresh and live test: NOT EXECUTED | PARTIAL | Includes duplicate, status, start-time, and cancellation refusal. |
| `BR-REG-002`–`BR-REG-004`, `BR-EVT-009`, `BR-CAT-001`–`BR-CAT-002`, `AC-005` | SQL Server constraints, Registration transaction, Category migration and guard | Existing relational tests; final execution: NOT EXECUTED | PARTIAL | Record separate forced-contention evidence if performed. |
| `UC-006`, `FR-REG-009`, `FR-REG-010`, `AC-006` | Organizer Registration view and authorized Event-first query | Owner/foreign/dual-role HTTP test; final browser checks: NOT EXECUTED | PARTIAL | Explicit SRS dual-role exception. |
| `UC-007`, `UC-008`, `FR-ADM-001`–`FR-ADM-007`, `AC-007` | Administrator Events, user-role, and Category modules | Existing admin tests; local checks: NOT EXECUTED; deployed checks deferred to Lesson 10 | PARTIAL | Confirm case-insensitive uniqueness, role refresh, owner retained. |
| `NFR-REL-001`, `AC-008` | EF Core persisted state and migration history | Refresh/restart or approved redeploy persistence: NOT EXECUTED | PARTIAL | Record the database-backed result across refresh or approved restart. |
| SRS §11, `NFR-SEC-005`, `AC-009` | Controlled form/business/authorization responses; shared Error view/handler | Negative tests and non-Development fault check: NOT EXECUTED | PARTIAL | Separate expected refusals from unexpected exceptions. |
| `AC-010` | `tests/Cems.Tests/` cumulative critical tests | Full test run; discovered case and pass/fail counts: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Actual execution mandatory; include capacity and authorization-sensitive cases. |
| `NFR-SEC-001` | Role and owner guards on protected endpoints | Direct HTTP and browser role/owner tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Enforce server role and ownership checks on every protected route. |
| `NFR-SEC-002` | ASP.NET Core Identity password handling | Framework/config review and authentication tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | No plaintext password persistence. |
| `NFR-SEC-003` | Anti-forgery form/tag-helper validation | Missing-token mutation tests/audit: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Check *all* applicable state-changing forms. |
| `NFR-SEC-004` | User secrets, ignored local configuration, host-provided production settings | Repository and deployment secret review: NOT EXECUTED | PARTIAL | No credential values in source control/evidence. |
| `NFR-PER-001` | Normal public browse/Details routes | Approved dataset up to 500 Events/2,000 Registrations; elapsed measurements: NOT EXECUTED | PARTIAL | Approximately two seconds under specified single-user conditions. |
| `NFR-PER-002` | Database-composed filtered/paged public query | Query review and SQL/HTTP observation: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Page size 10/25/50, filtering before materialization. |
| `NFR-USA-001`–`NFR-USA-004` | Role navigation, validation and operation feedback, confirmation forms | Actor/browser task matrix: NOT EXECUTED | PARTIAL | Observe actual usability and clear feedback. |
| `NFR-ACC-001`–`NFR-ACC-003` | Semantic Razor labels/headings and paging controls | Markup + keyboard focus/operation checks: NOT EXECUTED | PARTIAL | Include public page state and keyboard pagination. |
| `NFR-REL-002`, `NFR-REL-003` | Validation/authorization guards and transactional capacity | SQL/HTTP negative cases and final-seat evidence: NOT EXECUTED | PARTIAL | Rejected changes must be atomic; count must not exceed capacity. |
| `NFR-COM-001`, `NFR-COM-002` | Razor responsive pages and project-owned CSS | Two browsers and mobile/laptop viewport check: NOT EXECUTED | PARTIAL | Record versions and widths. |
| `AC-011` | Security, usability, accessibility, reliability, compatibility checks above | Final combined NFR results: NOT EXECUTED | PARTIAL | Mark this criterion met after the corresponding quality checks have been observed. |
| `AC-012` | Release artifact and approved deployment | Release handoff: record actual CI evidence; live URL, migration, startup and smoke checks: NOT EXECUTED | PARTIAL | Complete deployed verification in Lesson 10. |
| `AC-013` | Root `README.md`, repository layout and test/database instructions | README readability, commands/path review: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Validate actual prerequisites, TargetFramework, and setup steps. |

### Operational control and release-decision record

Keep these controls adjacent to, but distinct from, the SRS acceptance matrix:

| Control | Owner | Artifact or host evidence | Status | Next action |
| --- | --- | --- | --- | --- |
| `OPS-ACCOUNT` — abuse prevention and Identity policy | Application maintainer | HTTP 429, allowed/recovered requests, lockout settings | NOT VERIFIED | Confirm policy budget and tests |
| `OPS-HTTP-LOG` — metadata-only request diagnostics | Application/host operator | GET/429/500 log and redaction evidence; approved log category/sink/retention | NOT VERIFIED | Verify logged fields and decide host access/retention |
| `OPS-PRIV` — SQL and privileged identity separation | Deployment/DB/security owner | Runtime/migrator/DBA matrix and scoped permission check | NOT VERIFIED | Obtain principal approval |
| `OPS-SECRETS` — secret, session and proxy protection | Host operator | Secret/key custodian, cookie/TLS/proxy review | NOT VERIFIED | Inspect host configuration |
| `OPS-DATA` — data inventory and security events | Data/privacy owner | Roster exposure map and negative redaction test | NOT VERIFIED | Set retention/access decision |
| `OPS-SUPPLY` — advisory and artifact audit | Release maintainer | NuGet report, commit, SHA-256 digest | NOT VERIFIED | Review findings |
| `OPS-RECOVERY` — backup, SOP, runbook and playbook | DBA/operations/security owner | Restore rehearsal or tabletop; document references | NOT VERIFIED | Approve RPO/RTO and response owners |

For the Release handoff, record which controls you verified and which remain pending or blocked. Do not mark a host-dependent control as verified using local evidence alone. Resolve essential deployment controls and obtain any required exception approval before deployment in Lesson 10.

**Evidence context:** Run `dotnet build` and `dotnet test`, record the test results, and compare the manual inspector output with the expected scenarios. Both are necessary to evidence that requirements have been implemented and verified.

Confirm that your project builds, passes all tests, and runs without errors.

Stage and commit:

```cmd
git add .
git commit -m "Lesson 09: Implemented and Verified"
```

**Checkpoint:** Build, run the cumulative tests, and inspect the launch output before committing the completed lesson.

# Exercises

## Exercise: diagnose and repair an authorization regression

**Purpose and expected outcome:** Practice risk-based corrective maintenance by identifying a server-side authorization regression, implementing a minimal fix, and demonstrating that the correction preserves both the denial path and authorized behavior. This reinforces objectives 1, 2, 3, and 5.

**Prerequisites and SRS ties:** Begin from the accepted Lesson 8 checkpoint and a reviewed working branch or commit, following the established repository workflow. Use an locally reproduced or supplied **disposable** authorization regression that removes a server guard from one Organizer-owned or Administrator-only operation, never the production deployment. Relevant references include `BR-AUT-002`–`BR-AUT-004`, `NFR-SEC-001`, `AC-005`–`AC-007`, and `AC-009`.

**Task:** Inspect the supplied changed route or action, determine which role/resource boundary is missing, and reproduce the defect with an authorized actor and an actor who must be refused. Correct the narrow guard at the server boundary; preserve existing endpoints, validation, identity, and ownership decisions. Restore expected refusal semantics without exposing foreign data or modifying unrelated workflows.

**Hints or checkpoints:** Start from a direct URL or POST, not the navigation link. Compare the accepted controller guard to the source at the failing commit. A role check and a row-ownership filter answer separate authorization questions. Check whether the current request would still be denied if an unavailable button were manually submitted. Verify unauthorized requests leave the database unchanged.

**Deliverable:** A small reviewed diff; a source/requirement explanation identifying the lost boundary; one focused automated HTTP regression or extension to the existing appropriate test; and a short record of initial failure, correction, and observed result.

**Completion and verification:** Execute the focused test and the cumulative suite, then reproduce both the authorized success and the unauthorized denial with authenticated requests. Record actual method/case discovery and results, response behavior, and unchanged protected state. Record the observed outcome and the diagnostic step needed to complete the check.

**Challenge (optional):** Explain whether replacing the route's response with an application-wide generic 500 page would meet the SRS and why it would be an incorrect repair for an expected authorization refusal.

## Exercise: choose a fair account-request budget

**Scenario:** Students sign into CEMS during a campus event. Several browsers appear under one campus NAT address. An attacker elsewhere sends repeated login requests.

**Task:** Compare IP, username/account, and authenticated-user partitions for login and account creation. Sketch how the 429 response should read, which request continues normally, and how the policy avoids displaying whether a user account exists. Test one permitted request and one rejected request with the Lesson 9 HTTP policy.

**Completion check:** Explain one advantage and one false-positive/abuse failure for each key, and justify the lab budget separately from a production traffic decision.

## Exercise: trace excessive database privileges

**Scenario:** A deployed CEMS instance can connect to SQL Server only if `DefaultConnection` uses a database owner account. Schema migrations also run automatically using the web server credential.

**Task:** Separate the runtime, migration and instance-administrator powers. Identify which normal CEMS features require data access and which release steps need schema-changing authority. Propose the smallest privilege and deployment changes that preserve Identity, Registration and Category operations.

**Completion check:** Supply a revised authority matrix and a safe test showing that a runtime principal can complete a normal registration but cannot alter the schema.

## Exercise: preserve useful security evidence without exposing a roster

**Scenario:** A support ticket includes a screenshot of a foreign Event's registration list and a pasted server error that contains a database connection detail.

**Task:** Replace the evidence with an event ID, trace ID, actor role, request status, timestamp, and a redacted reproduction procedure using fictional users. Name who approves retention or access to the original evidence.

**Completion check:** A reviewer can distinguish 403/404/500 outcomes and reproduce the authorization problem without seeing participant names, email addresses or credentials.

## Exercise: respond to a compromised Administrator account

**Scenario:** An Administrator account grants itself Organizer membership, then opens the registration roster for an Event owned by someone else.

**Task:** Hold a short tabletop with an application operator, identity/security authority, database operator and privacy owner. Decide how to identify the event, contain access, preserve limited audit metadata, evaluate sessions and role assignments, escalate any disclosure decision, and restore safe service. Compare a simple self-grant prohibition with an independently governed privileged-access workflow.

**Completion check:** Submit a one-page timeline and decision log with named roles, safe containment steps, evidence custody and a recovery verification action.

## Optional extension: compare recovery architectures

An isolated backup restoration, point-in-time recovery, a SQL replica and a replacement application binary address different failure modes. For a failed CEMS schema migration and a lost hour of Registration records, compare which mechanism could recover the data, what prerequisites it needs, and how RPO and RTO would guide the institutional decision.

For the midterm, select **two** exercises from the added set and perform the Administrator-compromise tabletop. Preserve the existing authorization-regression exercise as the foundational corrective-maintenance task.

# Troubleshooting Common Problems

| Symptom | Likely cause / diagnosis | Correction / verification |
| --- | --- | --- |
| Baseline build fails before Lesson 9 edits | Wrong solution root, missing SDK/restore, stale local changes | Confirm `Cems.slnx`, inspect TargetFramework, restore/build from solution root, compare to starting commit. |
| Error handler returns another exception | `Error()` action/view model mismatch, missing view, inappropriate verb/authorization restriction | Reuse `Views/Shared/Error.cshtml`, pass its expected `ErrorViewModel`, keep safe action reachable for re-executed requests; verify HTTP 500 without sensitive details. |
| Error page exposes fault text | Development profile used or technical fields rendered in Razor | Start isolated local non-Development without launch profile; inspect handler and view; remove temporary fault afterward. |
| Expected Access Denied becomes generic 500 | Ordinary authorization refusal incorrectly thrown as an exception | Restore normal Identity/authorization result; keep exception path for unexpected failures only. |
| Non-Administrator can reach admin POST by URL | Missing server authorization or validation on a state-changing action | Restore server role guard and anti-forgery; exercise direct HTTP refusal and unchanged database rows. |
| Hidden action can be invoked anyway | UI visibility incorrectly treated as access control | Apply server role/ownership/state guard to the action itself and test forged requests. |
| A legitimate form submission unexpectedly returns HTTP 400 | Missing/invalid request-verification token, incorrectly configured form, or mismatched anti-forgery settings | Inspect form Tag Helpers and server validation; submit the expected token with the normal POST; retain deliberate missing-token tests as expected HTTP 400 cases. |
| Test suite cannot connect to SQL Server | LocalDB unavailable, incorrect disposable test connection, missing migration | Confirm inherited fixture configuration and test database; never redirect tests to a valuable application database. |
| Full test run reports fewer/more cases than anticipated | Parameterized theory cases, filters, skipped cases, or discovery differences | Run `--list-tests`, examine actual case results, and distinguish methods from individual executions. |
| A final-seat regression unexpectedly fails | Changed fixture data/clock, lost transaction/lock coordination, or real race | Inspect both request outcomes and persisted count; compare inherited service logic before modifying assertions. |
| Public pagination displays wrong results | Hard-coded `Take(10)`, premature materialization, dropped filter/page-size parameters, unstable sort | Preserve 10/25/50 and count/filter/order/Skip/Take; verify First/Last, empty and out-of-range semantics. |
| Performance timing appears inconsistent | Unrepresentative seed data, start-up warm-up, different host, timing method | Measure repeatedly under the stated approved dataset and environment; report conditions and variation. |
| Release succeeds but deployed app fails | Missing `DefaultConnection`, migration mismatch, runtime version, provider startup configuration | Check approved host configuration, target database migration state, logs with redaction, and artifact compatibility. |
| Production data disappears after deployment | Wrong database target or destructive schema/database reset | Stop deployment, follow the approved recovery procedure, confirm database identity and backup before future migrations. |
| README commands fail from repository root | Prior lesson paths incorrectly assumed sibling projects | Use `src/Cems/` and `tests/Cems.Tests/`; document command working directory and prerequisites. |
| Recorded traceability status conflicts with dated execution results | Test execution context, requirement scope, or status was entered incorrectly | Compare each status with the recorded command/scenario, date, environment, and outcome; correct the row to match observed results. |


| Legitimate users receive HTTP 429 on campus Wi-Fi | Several students share one NAT IP partition or a lab budget was reused in production | Inspect limiter partition keys and trusted proxy behavior; compare normal traffic and adjust the approved budget without bypassing authorization. |
| Account POSTs never receive HTTP 429 | `UseRateLimiter` missing, policy attribute omitted, or middleware placed before routing for endpoint policy selection | Inspect `Program.cs`, the named policy and the POST action attributes; rerun a bounded HTTP test with valid anti-forgery. |
| Expected HTTP request log is missing or lacks final 429/500 status | HTTP logging category filtered below Information; `UseHttpLogging` absent or placed after a short-circuiting component | Enable only the middleware category, check the test sink, and place the logger before the existing error handler and rate limiter without changing their order. |
| HTTP diagnostics contain credentials or roster values | Body/header/query logging was enabled or a sensitive identifier appears in the URL path | Restore the metadata-only allowlist, review route inputs and sink access, remove exposed copies per policy, and rerun the negative-disclosure check. |
| Identity lockout count never increases | Inherited `PasswordSignInAsync` passes `lockoutOnFailure: false` | Decide whether lockout is intended; configure the Identity policy and sign-in call together with generic response and tests. |
| Users are signed out after a host restart | Data Protection key ring is ephemeral, inaccessible or not shared as intended | Inspect the host key-ring location and service permissions; restore protected persistent keys per approved session policy. |
| SQL connection works only as `sa` or migration fails as runtime | Runtime or deployment principal has incorrect effective permissions | Compare actual EF queries and reviewed migrations with the SQL privilege matrix; correct principal grants through the DBA/deployment process. |
| HTTPS redirect loop occurs behind a proxy | Forwarded scheme not recognized or headers accepted from incorrect proxy sources | Inspect trusted proxy configuration, termination topology and cookie security; validate the external HTTPS request path. |
| Startup fails after promotion with a missing setting | Required nonsecret config or protected secret key was not provisioned in the target environment | Compare configuration inventory and host secret references; restore the approved setting without copying its value into logs. |
| NuGet audit cannot reach an advisory source | Offline SDK, blocked package feed or trust/configuration error | Record feed and SDK information; rerun with an authorized advisory source when reachable and retain the pending decision. |
| Error diagnostics contain roster emails | A view model, exception or request body was serialized into unrestricted logs | Narrow structured event fields, restrict access, remove exposed copies under policy and rerun the negative-disclosure test. |
| A backup exists but restore cannot proceed | Missing restore authority, incompatible target or lost backup-encryption key | Follow the recovery runbook with the DBA and protected key custodian; rehearse to an isolated database before approving the restore procedure. |

# Checking Your Understanding

<details><summary>Why might a small corrective patch be safer than a broad architectural refactor immediately before acceptance?</summary>

A narrow patch affects fewer existing contracts, keeps the inherited application more stable, and requires a smaller regression scope. A larger refactor is justified only when its benefits and verification cost address a material requirement or diagnosed defect.

</details>

<details><summary>Design the server-side checks needed when an Organizer requests the participant list for a supplied Event ID.</summary>

Require the appropriate authenticated role, load the requested Event from persisted data, and compare its trusted `OrganizerId` with the signed-in user. Apply the SRS's explicit Organizer-plus-Administrator exception when present. Scope the participant projection to the authorized Event and return the established refusal for an ordinary foreign Organizer. Exercise owner, foreign, and dual-role requests through direct HTTP cases.

</details>

<details><summary>How should the application respond when a Category is referenced by Events or a Participant repeats a Registration?</summary>

Treat both as expected business-rule refusals. Return controlled feedback with the established response semantics and keep referenced Category, Event, and current Registration rows unchanged. Use the generic unexpected-error route for unhandled application faults such as unexpected infrastructure failures.

</details>

<details><summary>What evidence differentiates `NFR-PER-002` from `NFR-PER-001`?</summary>

`NFR-PER-002` concerns query structure and bounded database-side search/filter/page retrieval before materialization; inspect code and query/HTTP behavior. `NFR-PER-001` concerns measured normal browse/Details duration against a specified approximate target, representative data volume, single-user conditions, and approved environment.

</details>

<details><summary>How do the automated final-seat regression and controlled SQL Server lock gate examine capacity reliability differently?</summary>

The automated relational regression sends selected competing requests and checks both responses and final persisted count. The controlled lock gate holds an Event row lock to expose a blocked-request schedule before releasing it, then checks the final outcome. Together, the two procedures examine selected concurrency paths of the same database-enforced capacity invariant.

</details>

<details><summary>What information should you record when evaluating `AC-010` using the inherited automated suite?</summary>

Record the executed command, date, environment and fixture, discovered test cases, executed and passed/failed/skipped cases, and the critical eligibility/capacity and authorization-sensitive scenarios covered. Compare the observed results with the acceptance criterion and record its supported status.

</details>

<details><summary>Describe the complete release and deployment sequence required to evaluate `AC-012`.</summary>

Build and publish the intended application revision and record its commit and checksum. In Lesson 10, you will configure the approved host, apply the approved database migration, start the application and exercise the required live workflows. Record the deployed URL, date, schema state and observed outcomes there.

</details>

<details><summary>How would you verify security for a protected operation that is hidden from an ordinary Participant's navigation?</summary>

Submit a direct authenticated request to the protected endpoint as that Participant, observe the expected Access Denied outcome, and check the persisted state for unchanged protected data. Also exercise the permitted actor to confirm that the same operation remains available with the appropriate server-side authorization.

</details>

<details><summary>What sequence would you perform to evaluate persistence across refresh and an approved application restart?</summary>

Create a known valid database-backed change with disposable data, record the affected row, refresh and revisit the page, then use the approved restart procedure and inspect the same row again. Record the database identity, application version, environment, dates, and resulting state.

</details>

<details><summary>Trace the key boundaries for an eligible Participant Registration POST and identify a useful negative test.</summary>

The request passes authentication and anti-forgery, receives trusted user identity, checks the current Event's Published/upcoming status and duplicate state, and executes the inherited atomic capacity decision against SQL Server. The response confirms success or provides a controlled refusal; the authoritative Registration rows determine availability. A competing final-seat attempt should leave at most `Capacity` current rows, with the rejected request creating no partial write.

</details>

<details><summary>Does receiving HTTP 429 prove that CEMS login is secure?</summary>

No. The response shows that a configured request budget was enforced for that request partition. Password hashing, anti-forgery, generic login feedback, proper session protection, recovery and external traffic controls remain separate mechanisms. An IP-based budget also has shared-network and distributed-client limitations.

</details>

<details><summary>What does production-safe HTTP logging add beyond `ILogger` security events, and what should it exclude?</summary>

HTTP logging supplies bounded request method, path, final response status and duration, which help diagnose an HTTP 429 or 500. Application security events separately record trusted actor/action/target/outcome metadata. Exclude bodies, headers, cookies, tokens and query values; restrict access to paths and log storage, and verify the logging category actually emits the expected entries.

</details>

<details><summary>Why is the dual-role registration rule not independent separation of duties if an Administrator can grant itself Organizer membership?</summary>

The request-time rule correctly requires Organizer membership, but the same Administrator controls how to acquire it. Effective separation requires independent role provisioning and approval, along with protection against controlled substitute accounts, credential resets, direct role-store edits and deployment-policy changes.

</details>

<details><summary>Why should SQL Server runtime and migration principals be different?</summary>

The runtime needs ordinary application queries and writes. Migration operations need schema-changing authority. Using a separate, controlled deployment principal reduces the damage possible through a compromised request handler and makes schema changes reviewable. The SQL Server administrator is a further authority distinct from the CEMS application Administrator role.

</details>

<details><summary>How do ASP.NET Core Data Protection keys differ from Identity password hashes?</summary>

Data Protection keys protect items such as authentication cookie tickets; a stable, protected key ring supports session continuity across permitted restarts or instances. Identity hashes enable password verification without storing plaintext passwords. The two have different storage, rotation and recovery needs.

</details>

<details><summary>What does a backup file tell you about recovery?</summary>

It identifies a potential recovery point. Restorability requires suitable permissions, a compatible restore target, intact backup media, a rehearsed procedure and checks of restored application data, identity relationships and migration history. RPO and RTO state how much data loss and downtime the institution can tolerate.

</details>

<details><summary>Which registration details belong in a privileged security-event log?</summary>

Record only metadata needed to investigate the action, such as trusted actor identifier, Event or user target ID, action, outcome, UTC time and correlation ID. Do not copy the participant roster, passwords, cookies or connection strings into the event record. Restrict access to identifiers and logs as operational data.

</details>

<details><summary>How can CEMS satisfy its functional SRS criteria while still needing operational work before a public launch?</summary>

Functional acceptance checks application behavior such as registration eligibility and protected access. A real hosting decision also depends on SQL privileges, secrets, TLS, key persistence, recovery, incident ownership and the treatment of participant information. These are related evaluations with different responsible parties and evidence.

</details>

<details><summary>Choose an SOP, runbook or playbook for each situation: planned release, lost SQL connection, suspected Administrator compromise.</summary>

Use a deployment **SOP** for the planned release, an outage **runbook** to diagnose and recover the SQL connection, and a security **playbook** to coordinate containment, evidence, privacy decisions and recovery after suspected compromise.

</details>

# Summary

Completing an application’s features does not mean it is ready for release. You must also verify that the features work correctly, protect sensitive information and remain reliable when users perform competing operations. In this lesson, you practiced connecting requirements to implementation and reproducible test evidence.

You examined complementary security controls: identity, authorization, ownership, request validation, protected state changes and safe error responses. You evaluated accessibility, browser compatibility, bounded database retrieval and performance using relational, authenticated HTTP, concurrency and browser tests. Live cloud verification follows in Lesson 10.

A reproducible delivery is a sequence of controlled transitions from source to artifact, configured runtime, compatible persistent data, and observed operational behavior. Reasoning through those transitions, explaining end-to-end responsibilities, and tracking operational decisions are transferable practices for future systems regardless of their rendering model, programming language, or deployment provider.

You also practiced online abuse prevention, configuring and verifying metadata-only HTTP request logging, separating SQL and application authorities, protecting authentication key material, classifying participant data, recording concise security events, reviewing NuGet advisories and preparing repeatable operational procedures. Each connects a familiar CEMS request to the people and infrastructure required to serve it safely.

The appendix also extends the Lesson 2 static asset configuration into production performance verification: endpoint-based delivery, content-based fingerprinting, HTTP caching, and compression can reduce repeated transfers and bandwidth usage. Browser network evidence helps distinguish asset-delivery improvements from server-side rendering and database performance, without weakening security or changing the SRS acceptance contract.

# Checkpoint

**Inherited baseline:** At the conclusion of Lesson 8, CEMS uses ASP.NET Core MVC/Razor, Identity, EF Core/SQL Server, and a fixed-clock convention with public filtered 10/25/50 pagination; Participant Registration and SQL Server capacity coordination; Organizer-owned Event/lifecycle and Registration oversight; and Administrator Event, role, and Category management. The Lessons 1–8 baseline includes a paginated all-owner/all-status Administrator Event list, corrected dual-role registration links, and an isolated xUnit project with relational/authenticated HTTP coverage. Lesson 9 adds independent-authority analysis and coordinated cross-workflow mutation tests; **complete the Lesson 9 changes on the new working branch**.

**New in this lesson:**

- Reviewed the inherited project and preserved its domain, authorization, pagination, transaction, and repository boundaries.
- Reconciled the non-Development `/Home/Error` path with the inherited shared Error view and improved its safe user-facing handling where needed.
- Maintained `docs/Project1-Traceability.md` with requirement-to-artifact references, status fields, and execution-context records.
- Extended the root `README.md` to document the actual solution layout, Development prerequisites, database migrations, testing, release handoff, and production configuration boundaries.
- Added a reproducible Release publication command and documented the release handoff for deployment, configuration, and migration in Lesson 10.
- Prepared a bounded hardening gap register covering protected routes, data queries, browser quality, and operational configuration.

**Production-readiness evidence added in this lesson:**

- Account-form rate limiting configured with an allowed, refused and replenished-request HTTP check; Identity lockout decision recorded.
- Metadata-only HTTP request/response logging configured with GET/429/500 evidence, sensitive-data exclusions and a recorded host sink/access/retention decision.
- Nonsecret configuration inventory, runtime/migration/DBA privilege matrix, key-ring/cookie/proxy policy and named host owners recorded.
- Participant-data inventory and security-event/redaction checks completed using fictional data.
- NuGet advisory review and Release artifact SHA-256 provenance recorded.
- Deployment SOP, SQL outage/restore runbook and compromised-Administrator playbook prepared, with a rehearsal record.
- Operational-control register updated alongside the existing SRS acceptance record.

**Resulting baseline for next lesson:** CEMS retains its accepted MVC/Razor and SQL Server workflows, hardened error response, updated README, traceability records, and tested Release package. Lesson 10 uses this baseline for cloud deployment and final acceptance.

**Release-readiness checkpoint:** Update `docs/Production-Readiness.md` with owners, environments and observed results for account abuse, HTTP diagnostics, SQL authorities, secrets and session keys, participant information, package advisories, recovery and incident handling. Link the deployment SOP and recovery/incident procedures from the README. Complete the limited HTTP abuse and redaction tests and one isolated rehearsal. Include the artifact digest and release-readiness decision. Mark unresolved host-dependent controls as pending or blocked for Lesson 10.

# Next Lesson Preview

Lesson 10 — Cloud Deployment, DevOps, and Midterm Delivery — continues Project 1. You will learn how to host CEMS using Azure for Students, compare manual, hybrid, automated and AI agent-assisted deployment, and verify the running application. The CI workflow and Release evidence from this lesson become the inputs to deployment.

You will complete live acceptance evidence and the midterm demonstration in Lesson 10 before moving to Project 2.

# Appendix

The appendix provides optional background for understanding the release decisions in this lesson. Cloud execution and live operational verification are covered in Lesson 10.


## Release strategies and delivery automation

A CEMS Release publication creates a versioned bundle of application assets for review and promotion. Deployment combines that artifact with host configuration, compatible persistent data, application startup, and live validation. Teams can automate these stages while maintaining clear approvals and traceable artifact versions.

### Manual release, continuous delivery, and continuous deployment

A **manual release** may use a checked build, reviewed migration procedure, and operator-triggered deployment. Its strengths are direct control and transparent approval; its costs include repetitive labor and inconsistent execution when steps are undocumented. **Continuous integration** automatically builds/tests proposed changes. **Continuous delivery** keeps a releasable artifact ready while deployment can still require approval. **Continuous deployment** automatically promotes qualifying changes into a target environment. These concepts describe different process stages; continuous integration does not imply automatic production deployment.

| Approach | Typical control | Benefit | Principal trade-off |
| --- | --- | --- | --- |
| Manual reviewed promotion | Operator follows approved checklist and verifies target | Simple to understand; strong human gate | Repetition and possible procedural drift |
| CI build and test | Pipeline executes tests for changes | Early regression feedback; repeatability | Quality depends on meaningful tests and correct fixture isolation |
| Continuous delivery | Approved artifact available for promotion | Predictable handoff, reproducible versions | Still requires environment management and deployment controls |
| Continuous deployment | Automated promotion on configured gates | Low manual release friction | Faster propagation of unnoticed defects if gates/rollback are weak |

For a small, bounded application, a reviewed Release artifact and approved deployment checklist can offer an appropriate balance of simplicity, safety, and repeatability. With frequent releases or multiple environments, automated builds, tests, artifact promotion, and approval gates can reduce procedural drift.

### Immutable artifacts, rollout patterns, and rollback

An **immutable artifact** is built once, identified by a version/commit, and promoted between environments rather than being rebuilt with different source on each machine. Its configuration remains external, allowing the same code to run against different appropriately secured databases. This strengthens provenance: the deployed version can be traced to the code and tests that produced it.

A simple stop/start deployment temporarily replaces the running version. A **rolling deployment** updates instances in stages; **blue/green deployment** prepares an alternate deployment and switches traffic after checks. A **canary** exposes a new version to a small subset of users before wider rollout. These strategies matter mainly when availability, traffic volume, or blast radius justifies their complexity. They can also be combined with automated quality gates rather than viewed as completely different types of systems.

Application rollback is easier when schema changes remain backward compatible. Rolling back a binary does not necessarily undo a destructive database migration. For CEMS, the critical lesson is to know the current artifact, current schema, saved data, and approved recovery mechanism before deployment.

## Production schema evolution and data recovery

CEMS reaches a database migration boundary when its Release artifact runs against the target SQL Server database. The development migrations created by earlier lessons describe schema history, including Registration integrity and Category uniqueness; their safe application requires more than issuing an update command.

### Reviewable migrations and environment identity

A migration script can be reviewed for the tables, constraints, indexes, and data transformations it changes. An operator must confirm the target database, expected starting migration, desired ending schema, and whether deployment credentials possess only the privileges needed. Some teams use pre-generated SQL scripts or migration bundles so application runtime accounts cannot silently change the schema. Others allow controlled CLI execution. Both can be valid when operational responsibilities are explicit and the resulting database version is verified.

A backup is useful only if its restoration process is known. Database recovery plans consider recent writes, recovery-point objectives, restore permissions, and whether a partially applied migration has left the schema in an intermediate condition. A destructive `DROP DATABASE` is not a recovery strategy for a persistent user-facing system.

### Expand/contract changes and compatible rollouts

Consider renaming an Event column while an old application instance might still be active. A one-step destructive rename can break that instance. An **expand/contract** sequence instead adds a compatible new column, temporarily reads/writes compatible representations, backfills data, switches the application, and removes the obsolete column only after old code no longer depends on it. The stages add complexity but help when old and new versions can overlap during deployment.

| Schema technique | Useful condition | Cost or hazard |
| --- | --- | --- |
| Direct reviewed migration | One coordinated application/schema switch with controlled downtime | Needs verified database target, backup, and strict rollout sequence |
| Idempotent deployment script/bundle | Repeatable operator-controlled promotion | Requires inspection of generated SQL and credentials |
| Expand/contract | Overlapping app versions or near-zero-downtime rollout | Intermediate data mapping and cleanup increase work |
| Backup and restore | Disaster recovery from bad data/schema state | Recovery time and potential loss of changes since backup |

Select a migration strategy according to deployment overlap, tolerance for downtime, database value, and recovery requirements. For CEMS, the approved migration gate protects application/schema compatibility and persistent Event, Category, and Registration data.

## Production observability and advanced performance diagnosis

CEMS exposes browser responses, server-side requests, and SQL Server data operations. **Observability** links these boundaries through diagnostic signals that help identify a failure's cause, locate request latency, and correlate an error with its server-side context while protecting sensitive data.

### Logs, metrics, traces, and correlation

**Logs** describe discrete events and failures; structured logs attach searchable fields such as request ID, route, severity, or safe domain identifiers. The earlier metadata-only HTTP logging exercise supplies a bounded request/response record; it does not itself configure central storage, application security events, aggregate metrics, or cross-service traces. **Metrics** summarize aggregate behavior—request counts, error rates, latency distributions, connection usage. **Traces** follow a request across components and time spans. Correlation IDs connect a generic browser error to server-side diagnostics without putting stack traces or connection details on the page. Protect log access and redact passwords, session cookies, connection strings, and unnecessary participant details.

| Signal | Example CEMS diagnostic question | Limitation |
| --- | --- | --- |
| Structured error log | Which route and request reference produced the generic error? | Must redact credentials and private data |
| Request latency metric | Is browse performance typically slow under realistic load? | Aggregate data does not identify a slow SQL statement on its own |
| Database query trace/plan | Does the selected page query scan or sort too many rows? | A plan may differ with query parameters, indexes, and data distribution |
| End-to-end trace | Is time spent in authentication, SQL, rendering, or network I/O? | Instrumentation adds cost and may not include every dependency |

### Latency distributions, query plans, and conditional optimization

The SRS acceptance test examines approximately two seconds for a specified single-user workload. Production performance engineering can additionally study median and high-percentile latencies, concurrent loads, and warm/cold request behavior. Choose the measure according to the operational question while retaining the SRS target for CEMS acceptance.

An index on filtering or ordering columns may reduce the work needed for a paginated query, but it also consumes storage and can slow writes. Execution plans help determine whether an index is actually useful. Caching can reduce repeated database reads, but cached Event status or remaining seats risk becoming stale just when capacity and cancellation decisions matter. A cache suitable for display is not automatically authoritative for a write invariant. Measure first, identify the actual bottleneck, and preserve server/database correctness while considering optimization.

Safe correlation, representative measurement, and database-level diagnosis form an operational improvement loop: observe a symptom, locate its responsible boundary, apply a bounded correction, and measure the resulting behavior.

### Static asset delivery, caching, and compression

Static assets, such as CSS, JavaScript, images, and fonts, contribute to page-loading time independently of MVC rendering and SQL Server query execution. Production performance optimization includes reducing the bytes transferred, avoiding unnecessary requests, and reusing unchanged resources. These optimizations complement security hardening but do not replace authorization, HTTPS, or browser response-header controls.

ASP.NET Core 10 supports endpoint-based static asset delivery through `MapStaticAssets()`. The build and publish processes discover eligible static web assets and generate a manifest containing asset endpoint information. `WithStaticAssets()` associates the static asset collection with mapped MVC endpoints so supported Razor Tag Helpers can resolve logical asset references to fingerprinted URLs. The Lesson 2 configuration uses these complementary mechanisms:

```csharp
app.MapStaticAssets();
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();
```

This is an endpoint-mapping excerpt, not a replacement for the complete inherited middleware pipeline. Retain the existing authentication, authorization, error-handling, and other operational controls. `UseStaticFiles()` remains useful for files outside the build-generated asset manifest, including runtime-generated public files. If both mechanisms are needed, review middleware ordering and asset exclusions so traditional middleware does not intercept requests intended for optimized endpoints. Do not place confidential files under `wwwroot`.

**Content-based fingerprinting** derives a version identifier from a resource's contents. It is a cache-busting technique: when a file changes, its fingerprinted URL changes, allowing the browser to request the new resource without discarding cached copies of unchanged resources. A fingerprint is not an authorization mechanism or a substitute for artifact-integrity verification.

| Technique | Illustrative URL or response behavior | Production trade-off |
| --- | --- | --- |
| Manual or release-based versioning | `/css/site.css?v=2.0.0` | Requires version maintenance; unchanged files may be downloaded again |
| Query-string fingerprinting | `/css/site.css?v=a7b3c9d2` | `asp-append-version="true"` supports traditional content-based versioning without endpoint-based delivery |
| Filename fingerprinting | `/css/site.a7b3c9d2.css` | Enables long-lived caching of versioned resources; references must resolve to the correct asset endpoint |
| HTTP cache revalidation | `ETag`, `If-None-Match`, and `304 Not Modified` | Avoids retransmitting unchanged content but may still require a network round trip |
| Precompressed asset delivery | `Content-Encoding: br` or `gzip` | Reduces transfer size for eligible assets; depends on publish output and client/host support |

The URLs and fingerprints above are illustrative. `MapStaticAssets()` registers asset endpoints independently of Razor references; `WithStaticAssets()` enables supported URL resolution rather than serving files itself. Inspect rendered HTML to confirm which versioning mechanism is actually in use.

HTTP `Cache-Control` directives govern reuse. Fingerprinted resources can use long-lived caching with `immutable` because changed content receives a different URL. Unversioned resources generally require a more conservative freshness or revalidation policy. Do not apply public immutable caching indiscriminately to personalized MVC responses, registration data, or authorization-sensitive content. Compression of eligible static assets during build/publish is distinct from runtime response compression of dynamically generated HTML.

**Production verification activity:** As a supplementary activity to the Production security and operational readiness review, inspect the approved deployed Release application using the browser's developer tools (Network panel). Use ordinary public CSS or JavaScript assets and avoid recording cookies, authorization headers, or private response data.

| Check | Procedure | Expected observation or decision |
| --- | --- | --- |
| Asset URL and delivery | Inspect rendered HTML and the corresponding Network requests | Supported references resolve to fingerprinted URLs where configured; assets return successfully and the page remains usable |
| Cold and warm cache | Load with browser caching disabled, then enable caching and repeat ordinary navigation | Compare transferred bytes and cache reuse; distinguish memory/disk cache hits from conditional requests and `304` responses |
| Cache policy | Inspect `Cache-Control` and `ETag` response headers | Versioned and unversioned resources have appropriate policies; record actual host behavior rather than assuming a particular header value |
| Compression | Inspect `Accept-Encoding`, `Content-Encoding`, and transferred/resource sizes for eligible CSS or JavaScript | Observe Brotli or gzip when negotiated and available; document host or asset limitations if absent |
| Cache busting | In an isolated Release build or approved test deployment, make a harmless CSS change, rebuild/publish, and compare the rendered asset URL before and after | Changed content receives a new fingerprinted URL; unchanged assets retain their identifiers under the same build configuration |
| Regression and security | Navigate the public catalog and exercise representative Razor forms; inspect browser errors and applicable security headers | Styles, scripts, navigation, and forms still work; CSP and other security controls remain effective |

Record the build configuration, deployed revision, browser, cache conditions, observed headers, and representative transfer sizes in the existing production-readiness evidence record. Compare like-for-like requests and distinguish network transfer savings from server response time. Development-mode behavior, browser reload semantics, proxies, and hosting configuration can affect observations; a missing compression header or cache hit requires diagnosis rather than an automatic conclusion that the application is defective. Do not modify the approved production deployment solely to perform the cache-busting experiment. This activity supplements, rather than replaces, the existing SRS performance and regression checks.

## Threat modeling, abuse prevention, and distributed defenses

### Map CEMS trust boundaries and attack paths

A CEMS attack begins when a caller crosses a boundary with more authority than the data supplied by that caller deserves. Draw the flows for a Visitor's public search, an anonymous Account/Login POST, an authenticated Participant registration, an Organizer's roster request, and an Administrator's role grant. Mark browser form values, authentication cookies, the server-resolved user, EF Core queries, SQL Server tables, and operational logs. On each flow, ask how a request could be spoofed, modified, replayed, observed by the wrong actor, or made too costly to serve.

A STRIDE-style review groups questions about spoofing, tampering, repudiation, information disclosure, denial of service and elevation of privilege. In CEMS, the same `EventId` has different meanings at different boundaries: it is a public catalog selector, a resource identifier for ownership checks, and a shared lock key for capacity decisions. Passing `EventId` from the browser does not prove ownership. A 429 response does not prove the target request was authorized. A security event that names the trusted acting principal can help reconstruct a role change without copying participant information.

### Compare local, distributed and perimeter request limits

A fixed-window limiter is straightforward but can allow a burst at the boundary between windows. Sliding windows or token buckets offer other fairness and smoothing properties; concurrency limits help protect expensive server work even when requests are infrequent. Partition keys may use trusted network identity, authenticated principal, route or a combination. Account identifiers must not be allowed to create an enumeration channel or a lockout attack.

A single in-process limiter maintains state on one application instance. Multiple CEMS instances may admit more aggregate requests than expected unless they share counters or an upstream gateway enforces a policy. A reverse proxy or web application firewall can reject traffic before ASP.NET Core spends resources, but cannot replace server ownership checks or database constraints. Distributed denial-of-service mitigation also involves network/provider controls, incident ownership, capacity planning and false-positive decisions. Test with a realistic campus-NAT scenario before narrowing a shared-IP limit.

## Production identity, session protection, and privilege governance

### Account lifecycle, MFA and recovery decisions

An account's security lifecycle includes provisioning, authentication, role changes, recovery, disabling and removal. CEMS permits ordinary account registration and administrator-controlled Organizer membership. A production institution may instead use campus single sign-on, verified email, MFA for privileged actions, password-reset support and review of dormant accounts. Each choice introduces dependencies: a trusted identity provider, accessible recovery path, rate limits, session revocation policy and ownership of abandoned accounts.

Time-bounded privilege elevation can reduce the period in which a compromised account may exercise administrative authority. Independent approval works only when the requester cannot provision or control approvers. Emergency access should be restricted, monitored and recoverable; adding a Super-Administrator role without protecting its account creation, credential reset, role assignment and policy source simply moves the same trust problem upward.

### Data Protection key-ring persistence and cookie lifecycle

ASP.NET Core uses Data Protection for secure application payloads such as Identity authentication tickets. Multiple instances need access to appropriate shared key material and consistent application isolation settings. A host must protect key storage against unauthorized read/write, persist keys across expected restarts, and establish a recovery path if key material is lost. Key rotation, retirement and revocation affect currently issued cookies; immediate forced sign-out can be an appropriate incident response when exposure is suspected.

Authentication cookie settings include HTTPS transport, HTTP-only access, SameSite behavior, expiration, renewal and potentially security-stamp validation. None of those replaces server-side checks on protected controller actions. An old cookie carrying stale role claims deserves particular attention after Administrator role changes; CEMS tests should distinguish the database role state from claims inside a still-valid session.

### Browser response headers and reverse-proxy trust

Security response headers protect a different boundary from Identity and anti-forgery. A Content Security Policy (CSP) can restrict where scripts, styles and other resources originate, and its `frame-ancestors` directive can restrict embedding of the application. `X-Content-Type-Options: nosniff` reduces MIME confusion; `Referrer-Policy` limits information carried to destinations; HSTS tells compatible browsers to prefer HTTPS after receiving a valid policy. Choose settings against CEMS's server-rendered Razor, Tag Helpers, static assets and actual deployment origin, then test Login, Event forms and navigation to avoid breaking permitted resources. A restrictive CSP introduced without testing can disable valid application behavior, while indiscriminately trusting proxy headers can undermine scheme and client-address decisions.

## SQL Server privilege separation, infrastructure and secret custody

### Design a permission boundary for application and migrations

The SQL Server `sa` login and `sysadmin` server role control the server; `db_owner` controls a database; object and schema permissions can be narrower. A CEMS runtime principal should be able to execute the approved EF Core/Identity queries for Users, Roles, Events, Categories and Registrations, but should not be the credential used to create tables, alter indexes or manage server logins. A deployment principal can perform reviewed migrations in a separate execution step, with its password or managed identity unavailable to normal request handlers.

A SQL Server security review looks at effective permissions, role membership, object grants, stored procedures, default schemas and application-generated SQL. Blindly adding `DENY` rules can conflict with needed operations, just as broad `GRANT` statements can bypass least privilege. Rehearse with a sacrificial database, inspect the permission failures, and apply only the minimal reviewed changes. Separate identities also allow a DBA to revoke a compromised runtime credential without automatically losing migration or recovery access.

### Protect the database network, secrets and backup keys

A production CEMS host should reach only the intended SQL Server endpoint over an approved network path. Network ACLs, firewalls, private endpoints and TLS reduce exposure; SQL credentials and key material still require restricted storage and rotation. Managed/integrated authentication can remove a stored SQL password from the application configuration, but shifts the responsibility to host identity provisioning and token permissions.

Backups and transaction logs contain sensitive registration and Identity data. Protect them with restricted access, appropriate encryption, retention and deletion, and a documented key custodian. Losing the decryption key can make an otherwise intact backup unusable; compromising that key can turn backups into a privacy breach. Test the full restoration path, not just the creation of backup media.

## Data lifecycle, incident response, and operational procedures

### Manage retention, exports, logs and reviews

Registration information moves through more surfaces than the primary SQL table: browser roster pages, email/contact workflows, administrative exports, logs, test fixtures, backup media and incident evidence. Map each copy, the permitted audience, the purpose and the decision owner. Keeping a record indefinitely because storage is inexpensive is not a retention policy. Deleting a row from the current application database also does not immediately remove it from backups, log archives or previously exported files.

Review privilege assignments and roster access on a defined operational cadence. Production monitoring may collect 429 spikes, unexpected 5xx responses, SQL connection faults, new Organizer grants or anomalous cross-owner roster access. Logs should remain queryable by authorized operators and protected against modification by the person being investigated. A security information and event management platform can correlate events across multiple systems, but CEMS's limited structured-action metadata is still a useful starting point.

### Run a controlled security incident tabletop

Start with a precise trigger: an Administrator self-grants Organizer membership, requests a foreign Event roster, and the application logs both actions. Assign a facilitator, application operator, security/identity owner, DBA, data/privacy owner and recorder. Move through detection, triage, safe containment, evidence preservation, investigation, credential/session decisions, appropriate policy-governed communication, recovery and lessons learned. Ask which actions require an additional approval and what evidence distinguishes a legitimate role assignment from misuse.

Use a short decision log rather than a theatrical simulation. Record the event time and observed identifiers, who can invalidate the account or sessions, which data may have been exposed, who decides notifications, and how normal operations resume. The deployment SOP is not a substitute for this playbook; it handles a planned change rather than evolving security facts and shared responsibility.

## Supply-chain assurance and release integrity

### Build a dependency inventory and patch policy

A software bill of materials (SBOM) identifies the components of a release, including transitive dependencies. NuGet's vulnerability reports provide a starting point for reviewing advisories and available fixes. Automated dependency updates can reduce delay but can also break EF Core model configuration, Identity integration or build/runtime compatibility. Require an identified affected component, an exposure assessment, a chosen remediation, a bounded regression and a tracked exception when an immediate patch is impractical.

Other checks can include secret scanning, static application security testing (SAST), dynamic HTTP/security testing (DAST) and dependency license review. Each examines a different kind of evidence. Scanners can miss application-specific ownership errors or flag paths that are unreachable in the deployed configuration. Use findings to direct human investigation and verified tests, not to infer a universal security score.

### Establish artifact provenance and promotion controls

Record source commit, build SDK, dependency resolution, build configuration, artifact digest, migration list and target environment. A checksum detects whether two artifacts have the same content; a digital signature adds evidence about which authorized signer approved an artifact when keys are protected. Build attestations and a controlled CI pipeline can further connect source, tests and generated output. The deployment operator still needs a verified SQL target, protected configuration, recovery path and a promotion decision.

For CEMS, a useful release manifest is short: `commit`, `TargetFramework`, `sdk`, `artifact_sha256`, `migration_head`, `target`, `approver`, and `smoke_test_reference`. No roster data or secret values belong in the manifest. Retain the ability to identify exactly which release created an unexpected error or migration outcome.

## Recovery architecture, service objectives, and scaling

### Choose recovery capabilities and service targets

A full backup, differential backup, transaction-log chain, point-in-time restore and standby replica offer different recovery capabilities, costs and operational requirements. Availability mechanisms may keep service running during one class of failure while propagating accidental deletion to another replica. A successful failover is therefore not equivalent to restoration of correct data. Select mechanisms using institutional RPO and RTO targets, SQL Server edition/host features, approved backup encryption, operator responsibilities and rehearsal results.

Service level indicators (SLIs) describe measured behavior such as request success or latency. Service level objectives (SLOs) state an operational target for those indicators; service level agreements (SLAs) may add contractual consequences. A campus Events service may prioritize reliable Registration and role mutations differently from anonymous browsing during peak enrollment. Monitoring and alert ownership should reflect actual usage and staff response capacity, not guessed enterprise targets.

### Scale requests without weakening shared invariants

CEMS's current Registration count is authoritative database state. Caching it for display may be tolerable with a clearly stale label, but using a cached seat count to approve a Registration would break the final-seat transaction boundary. Multiple web instances also need common Data Protection keys and an abuse-control policy that covers aggregate requests. Retries after connection timeouts must consider whether a prior POST committed before the response was lost; duplicate protection and idempotent behavior are more important than blindly retrying every write.

Health probes can distinguish “process responds” from “database-backed operations are available,” but an expensive deep probe can itself overload a failing database. Request timeouts, circuit breakers, controlled retry budgets, queue limits and back-pressure protect resources at different layers. Choose them in relation to CEMS's SQL lock ordering, expected campus peak traffic and the approved operational objectives.
