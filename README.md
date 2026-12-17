# Personal OS

A personal life management system, starting with a Daily Planner. The backend is a modular monolith built with ASP.NET Core and Clean Architecture. A native SwiftUI iOS client is planned.

## Current status

Backend infrastructure and PostgreSQL connectivity are implemented. The Planner domain and EF Core mapping are implemented and CI has passed. The initial database migration is in progress; CRUD endpoints, authentication and iOS client are not yet implemented. This is a development setup, not a production deployment guide.

## Planner domain (in development)

The approved initial task model uses an optional date-only due date, four priorities (Low, Normal, High, Urgent), and statuses Pending, InProgress, Completed and Cancelled. Domain implementation has passed CI. No additional setup, migration or API endpoint is required for this step.

## Prerequisites

- Git
- .NET 10 SDK (see `global.json` for the required SDK version)
- Docker with Docker Compose v2, running locally

## Getting started

Clone this repository using its GitHub clone URL and open a terminal in the cloned `personal-os` directory. The commands below use a POSIX shell (macOS/Linux).

### 1. Start PostgreSQL

```bash
cd infrastructure/docker
cp .env.example .env
```

Edit `.env` and set a local database password. Keep this file private. The example database and username are `personal_os`.

```bash
docker compose up -d
docker compose ps
cd ../..
```

Wait for PostgreSQL to become healthy. Port 5432 is exposed on localhost only. An existing database volume retains its original credentials even if `.env` changes.

### 2. Configure and run the API

From the repository root:

```bash
cd services/api
dotnet tool restore
dotnet user-secrets init --project src/PersonalOS.Api
dotnet user-secrets set 'ConnectionStrings:Planner' 'Host=localhost;Port=5432;Database=personal_os;Username=personal_os;Password=YOUR_LOCAL_PASSWORD' --project src/PersonalOS.Api
dotnet restore PersonalOS.slnx
dotnet build PersonalOS.slnx --no-restore
```

Once the initial migration files are committed, apply them to the local development database before starting the API:

```bash
dotnet ef database update \
  --project src/Modules/Planner/PersonalOS.Planner.Infrastructure \
  --startup-project src/PersonalOS.Api \
  --context PlannerDbContext \
  -- --environment Development
```

```bash
dotnet run --project src/PersonalOS.Api --launch-profile http
```

Replace `YOUR_LOCAL_PASSWORD` with the password in `.env`, and adjust the database and username if changed. Never commit credentials. If the HTTP launch profile differs, use the development profile in `Properties/launchSettings.json` and the URL printed by the API.

### 3. Verify the API

The development HTTP address used during testing is `http://localhost:5151`. Adjust it if the startup output differs.

| Endpoint | Purpose |
| --- | --- |
| `/scalar` | Interactive API reference (Development only) |
| `/openapi/v1.json` | OpenAPI document (Development only) |
| `/health/live` | API liveness |
| `/health/ready` | Database readiness |

```bash
curl -i http://localhost:5151/health/live
curl -i http://localhost:5151/health/ready
```

Both health endpoints should return HTTP 200 when PostgreSQL is available. If PostgreSQL stops, readiness should return 503 while liveness remains 200.

## Database migrations

The initial migration `InitialPlannerSchema` is planned for Phase 4.5; generation and application are not yet verified. Once committed, use the database update command in Getting started. Do not generate a new migration just to run an existing clone. Migration files and the model snapshot belong in source control. From `services/api`, review the generated SQL with:

```bash
dotnet ef migrations script \
  --project src/Modules/Planner/PersonalOS.Planner.Infrastructure \
  --startup-project src/PersonalOS.Api \
  --context PlannerDbContext \
  -- --environment Development
```

The expected tables are `planner.tasks` and `planner."__EFMigrationsHistory"`. Apply migrations explicitly; the API does not automatically migrate on startup.

## Run tests

From `services/api`, with Docker running:

```bash
dotnet test PersonalOS.slnx
```

The solution contains unit, architecture and integration tests. PostgreSQL integration tests use Testcontainers to create isolated temporary database containers, independent of the development database. The first run may download a Docker image.

### Planner domain unit tests

From `services/api`, run the unit test project independently:

```bash
dotnet test tests/PersonalOS.UnitTests
```

These tests do not require Docker or a database. The Phase 4.3 implementation adds task editing and tests for task creation, lifecycle transitions, validation and editing restrictions. Completed and cancelled tasks cannot be edited. The domain tests are under `tests/PersonalOS.UnitTests/Planner/Tasks/`. This step introduces no additional NuGet packages or database setup. The user reported successful CI; local full integration testing remains blocked by the Docker issue below.

## Stop local services

Stop the API with Ctrl+C. From the repository root:

```bash
cd infrastructure/docker
docker compose stop
```

This preserves the database volume. Do not remove volumes unless you intend to delete local data.

## Repository structure

```text
apps/ios/                 # Planned native iOS client
services/api/             # ASP.NET Core solution
  src/PersonalOS.Api/     # API host / composition root
  src/Modules/Planner/    # Domain, Application, Infrastructure, Presentation
  tests/                  # Unit, architecture and integration tests
infrastructure/docker/    # Local PostgreSQL setup
docs/                     # Project documentation
.github/workflows/        # CI configuration
```

## Development workflow

Create feature branches from `dev`, open pull requests into `dev`, and merge validated releases into `main`. Follow Conventional Commits. GitHub Actions validates backend changes.

## Planner persistence (Phase 4.4)

The EF Core mapping uses `planner.tasks`, application-generated UUIDs, string status and priority values, optional date-only due dates, and UTC timestamps. Title and description limits are 200 and 4000 characters respectively. Mapping and validation changes have passed CI. The initial migration was pushed and CI passed; apply it locally using the migration instructions above.

## Known issue: local Testcontainers on macOS

Local integration tests may fail with `DockerUnavailableException` even when `docker info` succeeds. In the reported environment, selecting the `desktop-linux` context and setting `DOCKER_HOST` to the Docker Desktop socket did not resolve the issue. GitHub Actions CI passed for the preceding changes. The root cause is under investigation; no confirmed workaround is available. Unit and architecture tests can be run separately from `services/api`:

```bash
dotnet test tests/PersonalOS.UnitTests
dotnet test tests/PersonalOS.ArchitectureTests
```

This does not replace full integration testing. Keep integration tests enabled in CI.

## Planner application (Phase 4.6)

The Create Task use case uses a command and handler, a task-specific repository interface, and a unit of work backed by the scoped PlannerDbContext. It introduces no additional NuGet dependencies or database migrations. The handler is exposed by the proposed Phase 4.7.1 controller. Create Task CI passed. Existing setup and migration commands remain unchanged.

The Get Task and Get Tasks use cases return DTOs using read-only EF Core projections. List queries use offset pagination (page 1, default size 20, maximum 100) and stable ordering by creation time and ID. No new dependencies, migrations or HTTP endpoints are introduced. CI for these read use cases passed.

The Update Task use case loads a tracked domain entity, applies existing domain rules and persists changes through the shared unit of work. Missing tasks return false. No additional setup, packages or migrations are required. Update Task CI passed. Optimistic concurrency protection is not yet implemented.

The lifecycle commands (Start, Complete and Cancel) reuse the tracked repository and shared unit of work, enforcing transitions in the domain. Missing tasks return false; invalid transitions raise domain exceptions. No new setup, dependencies or migrations are required. Lifecycle command CI passed.

### Application unit tests

Application handler tests use xUnit and the test-only NSubstitute 6.2.0 dependency, managed centrally in `Directory.Packages.props`. Normal `dotnet restore` installs it; no extra manual setup is needed. Create Task tests passed CI.

From `services/api`, run:

```bash
dotnet test tests/PersonalOS.UnitTests --filter FullyQualifiedName~Planner.Application
dotnet test tests/PersonalOS.UnitTests
```

These tests do not require Docker or PostgreSQL. Query, update and lifecycle tests were added (31 planned application cases in total). The user confirmed CI success.

## Planner REST API (Phase 4.7.1)

After starting PostgreSQL, applying migrations and running the API as described above, open `http://localhost:5151/scalar` in Development. The proposed controller exposes:

| Method | Path | Success |
|---|---|---|
| POST | `/api/v1/planner/tasks` | 201 |
| GET | `/api/v1/planner/tasks?page=1&pageSize=20` | 200 |
| GET | `/api/v1/planner/tasks/{id}` | 200 |
| PUT | `/api/v1/planner/tasks/{id}` | 204 |

Example POST JSON:

```json
{"title":"Learn SwiftUI","description":"Build the first iOS screen","priority":"high","dueDate":"2026-12-20"}
```

Missing tasks return 404. Phase 4.7.4 proposes camelCase string enum values (low, normal, high, urgent); numeric enum values will be rejected after the change. No additional dependencies or migrations are required. Controller CI passed; manual endpoint verification is not separately confirmed. Global error mapping passed CI; lifecycle endpoints are the current step. Authentication, ownership checks and optimistic concurrency are not yet implemented; keep this development API local.

## API error handling (Phase 4.7.2)

The proposed error handling uses ASP.NET Core `IExceptionHandler` and Problem Details (RFC 9457). Invalid task transitions return 409, invalid pagination returns 400, missing tasks return 404, and unexpected failures remain 500. No new dependencies, migrations or setup are required. CI passed; manual HTTP verification remains unconfirmed.

See [Technologies & Modern Practices](docs/TECHNOLOGIES.md) for a concise technical learning log.

State-transition tests assert the exact `PlannerTaskStateException` type; input-validation tests retain their original argument exception types. Phase 4.7.2 test corrections passed CI.

## Lifecycle endpoints (Phase 4.7.3)

| Method | Path | Success |
|---|---|---|
| POST | `/api/v1/planner/tasks/{id}/start` | 204 |
| POST | `/api/v1/planner/tasks/{id}/complete` | 204 |
| POST | `/api/v1/planner/tasks/{id}/cancel` | 204 |

No request body, new dependencies or migrations are required. Missing tasks return 404; invalid transitions return 409. Start requires Pending, complete requires InProgress, and cancel accepts either active state. Test with Scalar and verify final state with GET. User reports implementation working and CI active; individual HTTP results remain unverified. Keep the API local until authentication and authorization are implemented.

## API contract validation (Phase 4.7.4)

Configure System.Text.Json string enum conversion with camelCase and integer values disabled. Verify the seven routes, enum schemas, 201 Location header, and 400/404/409 responses in Scalar and `/openapi/v1.json`. No additional packages or migrations are required. CI passed according to the developer; the full manual checklist remains unconfirmed.

## API integration testing (Phase 4.8.1 — proposed)

From `services/api`, run:

```bash
dotnet restore PersonalOS.slnx
dotnet test tests/PersonalOS.IntegrationTests --filter FullyQualifiedName~PlannerApiSmokeTests
```

Requires running Docker. WebApplicationFactory hosts the API in-process and Testcontainers starts an isolated PostgreSQL 18 instance. The fixture applies migrations automatically to the test database only. No development database or manually configured test password is needed. Proposed Microsoft.AspNetCore.Mvc.Testing version: 10.0.10; resolution and CI pending.

Integration test troubleshooting: the current CI run passes 45 unit tests but fails three API smoke tests during startup because the Planner connection string is missing. The proposed factory fix supplies the container connection string through early host configuration; CI verification is pending. No GitHub database secret should be necessary.

### Task management HTTP tests (Phase 4.8.2)

The developer confirmed CI success for the API smoke tests after the early host configuration fix. The next six proposed tests cover create, read, paginated list, update and missing-task responses using real HTTP and PostgreSQL. From `services/api`:

```bash
dotnet test tests/PersonalOS.IntegrationTests --filter FullyQualifiedName~PlannerTaskManagementTests
```

Requires Docker; the fixture creates its own database. New tests are pending implementation and CI verification. No additional dependencies or migrations.

### Lifecycle HTTP tests (Phase 4.8.3)

CI success for Phase 4.8.2 was confirmed by the developer. The proposed lifecycle suite covers 15 scenarios, including successful state transitions, conflict responses with ProblemDetails, unchanged persisted state after rejection, and missing-task responses. From `services/api`:

```bash
dotnet test tests/PersonalOS.IntegrationTests --filter FullyQualifiedName~PlannerTaskLifecycleTests
```

Docker is required. Each test creates its own task in the isolated fixture database. Implementation and CI verification of this suite are pending; no new packages or migrations are required.

### Validation and error handling HTTP tests (Phase 4.8.4)

Phase 4.8.3 CI success was confirmed. The proposed validation suite covers 18 cases for invalid input, malformed JSON, pagination bounds, and rejected updates. It checks structured HTTP 400/409 responses and persisted state after rejected updates. From `services/api`:

```bash
dotnet test tests/PersonalOS.IntegrationTests --filter FullyQualifiedName~PlannerTaskValidationTests
```

Docker is required. No new dependencies or migrations. Implementation and CI verification are pending.

### Phase 4 completion status

The validation and error handling suite passed CI according to the developer. Initial Daily Planner backend implementation and automated test stages are complete; integration into `dev` is pending. Run `dotnet test PersonalOS.slnx` from `services/api` with Docker available to execute all test projects. The API remains a local development prototype without authentication or authorization; do not expose it publicly.

## iOS application (Phase 5 — in progress)

The developer reports the backend integration pull and CI succeeded. Native iOS initialization is planned under `apps/ios/`; the app is not yet runnable. Existing backend setup instructions remain applicable.

On macOS, install and launch Xcode, then inspect the toolchain:

```bash
xcodebuild -version
swift --version
xcode-select -p
xcrun simctl list devices available
sw_vers
```

The proposed deployment target is iOS 18.0, subject to toolchain and device compatibility. Project creation and simulator build instructions will be finalized after the environment is confirmed.

### iOS initialization (in progress)

Developer-reported environment: Xcode 27.3 (27C47), macOS 27.2.1 (26B131), iOS simulator runtime 27.3. Swift version pending. Select full Xcode with `sudo xcode-select --switch /Applications/Xcode.app/Contents/Developer` if needed.

Create the PersonalOS iOS App template under `apps/ios/` using SwiftUI, Swift Testing and XCTest UI tests, no storage template and no nested Git repository. Proposed minimum deployment target: iOS 18.0. Once the project is committed, open its `.xcodeproj` in Xcode, select an available iPhone simulator and press Cmd+R. Use `xcrun simctl list devices available` to inspect devices. Project creation and first run are not yet confirmed.

### iOS initialization verification
Reported development toolchain: Apple Swift 6.4.4, Xcode 27.3. The generated SwiftUI preview is visible; simulator execution and minimum deployment target are pending verification. Set the intended iOS 18.0 target in target Build Settings (`IPHONEOS_DEPLOYMENT_TARGET`). Verify the app belongs to the existing monorepo using `git rev-parse --show-toplevel` and `git branch --show-current` before committing.


### iOS build and run (initial project, verification pending)
The generated iOS project belongs to the monorepo on `feature/initialize-ios`; Xcode branch display is now correct according to the developer. From the repository root, open:

```bash
open apps/ios/PersonalOS/PersonalOS.xcodeproj
```

Select an available iPhone simulator in Xcode and press Cmd+R to run or Cmd+U to test. No backend connection is required for the initial template. The proposed minimum deployment target is iOS 18.0; verify in target Build Settings.

Command-line simulator build (requires full Xcode and installed iOS simulator SDK):

```bash
xcodebuild \
  -project apps/ios/PersonalOS/PersonalOS.xcodeproj \
  -scheme PersonalOS \
  -configuration Debug \
  -destination 'generic/platform=iOS Simulator' \
  CODE_SIGNING_ALLOWED=NO build
```

Initial build and tests are pending developer confirmation. Keep Xcode project metadata and shared schemes in Git, but exclude user-specific settings, build output and signing credentials. iOS CI is not yet configured.

### iOS continuous integration (proposed)
The iOS workflow `.github/workflows/ios-ci.yml` uses the GitHub-hosted `xcode-27` ARM64 runner and selects Xcode 27.3. It builds and tests the PersonalOS scheme on an available iPhone simulator running iOS 27.3 without signing credentials. Pushes to main, dev, feature and fix branches and PRs to main/dev trigger the workflow when iOS files or the workflow change. Manual execution is also configured (GitHub requires the workflow on the default branch for manual dispatch). Test result bundles are retained for seven days. The API workflow remains independent. Verify the first successful run in GitHub Actions; the workflow is proposed and has not yet been validated in this repository. Runner toolchains can change over time.
