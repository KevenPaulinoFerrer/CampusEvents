# **Project: Campus Events Management System (CEMS)**
## **Capstone — Instructions**

Revision: 2026.11.23.1

# Instructions

Develop **one CEMS application incrementally** by following the assigned lessons 1-9 in sequence.

# Grading Rubric

## General Grading Rules

Before submitting make sure you understand these rules:

- [10Pts.] Deduction for each day or fraction delivered late up to -50Pts.
- [15Pts.] Deduction for reading from a script or not showing face on code-walkthrough video.
- [0Pts.] Automatic zero (0/F) for delivering broken/private GitHub link.
- [0Pts.] Automatic zero (0/F) for delivering broken/private YouTube links.
- [0Pts.] Automatic zero (0/F) for repositories that do not clone or build successfully.
- [0Pts.] Automatic zero (0/F) for broken, poor or no video/audio.
- [0Pts.] Automatic zero (0/F) for copying another person repository.

## GitHub Repository (25 Points)

Share a ***public*** GitHub repository link. The repository ***must*** include:

- [5Pts.] Solution / .gitignore / App Project(s) / Source Code / EF Core Migrations
- [5Pts.] Tests Project / (Completed) SRS Requirement Traceability Matrix in `RTM.MD`
- [5Pts.] CI / GitHub Actions YAML for integration
- [5Pts.] CD / GitHub Actions YAML for deployment
- [5Pts.] Incremental lesson commit history / safe repository hygiene\* / reproducible clone-build-deploy instructions in `README.MD`\*\*

\* Do not commit production secrets, real participant data, local databases, generated build folders, or service credentials.  
\*\* Include a working deployment URL in `README.MD`.

## Demo Video (50 Points)

Record a 5-to-7-minute video\*. The video ***must*** include:

- [ 4Pts.] Successful: git clone / dotnet restore / dotnet build / dotnet test
- [15Pts.] CI: GitHub Actions commit or button triggered / passed build-tests
- [15Pts.] CD: GitHub Actions deployment job / successful remote release
- [16Pts.] UC-001 – UC-008\*\*

\* You may edit, cut, or time-lapse the video.  
\*\* All use-case must be run on the deployed URL, not `localhost`.

### Checklist

- [ ] **30s — Scaffolding**: Clone, build, restore, and test the repository.
- [ ] **30s — CI evidence**: Show GitHub Actions CI and trigger run via commit or button.
- [ ] **30s — CD evidence**: Show GitHub Actions CD job and successful deployment.
- [ ] **30s — UC-001**: Browse/search/filter/page and Event Details.
- [ ] **30s — UC-002**: New-account registration, login, protected access, and logout.
- [ ] **30s — UC-003**: Register as a Participant in an event, verify changed availability.
- [ ] **30s — UC-004**: Show registration list, cancel the registration, and verify released capacity.
- [ ] **30s — UC-005**: Show owned events management, draft creation, publication, edit, cancellation, and eligible draft deletion.
- [ ] **30s — UC-006**: Show the registrations, current count, and remaining capacity.
- [ ] **30s — UC-007**: Show Administrator grant/remove Organizer membership and Category create/edit/delete.
- [ ] **30s — UC-008**: Show the cross-owner Event list, paging, and eligible published event cancellation.

**NOTE**: You may seed or prepare a list of users and events before recording the demo.

## Code-Walkthrough Video (25 Points)

Record a 10-to-15-minute video\*. The video ***must*** include:

1. **Successful Registration (9 Points)**: As an authenticated Participant, register for an eligible future Published Event. Trace the browser POST, routing/middleware, Identity, authentication, anti-forgery, controller, business logic (time/status/capacity checks), transaction or Event-row locking, database persistence, confirmation/redirect and updated count.

**NOTE**: You may need to open the same event registration page in different tabs before registering in the first scenario to be able to demonstrate the second scenario, otherwise, the registration button will become unavailable.

2. **Duplicate Registration Rejection (8 Points)**: Attempt registration when already registered. Trace the request back through the application duplicate check, explain the defense-in-depth database duplicate registration guard, the refusal/feedback, and evidence that the registration count **did not increase** nor was persisted in the database.

3. **Foreign-Organizer Non-Published Event Detail Request Denial (8 Points).** Sign in as an *Organizer-only* account and request an Event owned by another Organizer (by changing the Event ID directly in the URL). Trace role enforcement, resource lookup and owner predicate, expected refusal, and evidence that no event details are disclosed. Explain why the application responds with a HTTP 404 Not Found instead of a HTTP 403 Forbidden.

\* Setup OBS Studio to face/webcam as picture-in-picture and the IDE/web browser.

### Checklist

- [ ] **5-8 minutes — Successful Registration**
- [ ] **3-4 minutes — Duplicate Registration Rejection**
- [ ] **2-3 minutes — Foreign-Organizer Non-Published Event Detail Request Denial**

***WARNING***: Reading from a script is not allowed. You will receive a -15Pts. deduction if I cannot see your face in the video (to corroborate that you are not reading a script).

## BONUS: Advanced Scenarios (+10 Points)

For full points bonus scenarios must be **demonstrated and explained**, not merely shown as code.

1. **Concurrent Last Seat**: Two independently authenticated competing requests against one remaining place. Trace database concurrency exception and conflict response.
2. **Safe Unexpected-Error Response**: Trigger a fault. Trace exception middleware and user-facing response. Show that logs are safe and do not disclose sensitive data.

# Deliverables

Deliver the following:

- GitHub repository link.
- YouTube demo video link.
- YouTube code-walkthrough video link.

### Checklist

- [ ] GitHub repository is **Public**, not Private.\*
- [ ] YouTube videos are **Public or Unlisted**, not Private.\*
- [ ] Verify the entire recording has clear audio and video.
- [ ] **Closed captions (CC) are mandatory on both videos**. Set the correct spoken language, allow YouTube to generate captions, **review/correct errors**, and verify a selectable, readable CC track is actually present. If automatic captions fail, upload corrected captions manually.
- [ ] **Demo Video** may be cut/time-lapsed to remove or condense waiting.
- [ ] **Code-Walkthrough Video** continuous readable IDE/browser screen sharing, and **webcam picture-in-picture showing the student's face**. **No script reading!** Consulting a checklist or outline is allowed, but explanations must be in the student's own words and grounded in the visible code.

\* Test each link in a Incognito/InPrivate web browser window or different web browser.

# Related Reference Documentation

- GitHub Actions for .NET: <https://docs.github.com/en/actions/tutorials/build-and-test-code/net>
- OBS Studio Quick Start: <https://obsproject.com/kb/quick-start-guide>
- OBS webcam setup: <https://obsproject.com/kb/faq-webcam>
- YouTube automatic caption guidance: <https://support.google.com/youtube/answer/6373554>
