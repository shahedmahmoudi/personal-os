# Project Documentation



## 2026-12-12 — Phase 3.5: NU1605 diagnosis
- User restore output confirms five NU1605 errors caused by direct pins of EF Core and DependencyInjection.Abstractions 10.0.0 conflicting with transitive minimum 10.0.10 requirements.
- Proposed central version changes (pending user confirmation): Microsoft.EntityFrameworkCore 10.0.0 → 10.0.10; Microsoft.EntityFrameworkCore.Design 10.0.0 → 10.0.10 (alignment); Microsoft.Extensions.DependencyInjection.Abstractions 10.0.0 → 10.0.10. Other 11 package pins unchanged.
- Keep TreatWarningsAsErrors enabled. Run restore, build, test sequentially. Check local dotnet-ef version and align to 10.0.10 if necessary after successful restore. Npgsql provider remains 10.0.0 pending dependency resolution.
- No successful restore/build/test or readiness verification yet. Branch: feature/initialize-persistence. Do not commit until verified.

## 2026-12-12 — Phase 3.6: PostgreSQL integration testing
- User requested commit and next step; successful restore/build/test/readiness and exact updated package pins have not been explicitly confirmed. Phase 3.5 commit is conditional on those checks: `feat(persistence): add database readiness health check and align package versions`.
- Continue on `feature/initialize-persistence`.
- Plan: use Testcontainers.PostgreSql in existing PersonalOS.IntegrationTests with temporary postgres:18, independent of development database; no migrations or entities yet. First test will verify actual database connectivity.
- Check Docker, install Testcontainers.PostgreSql, record exact resolved version in central package baseline, add direct IntegrationTests reference to Planner.Infrastructure, restore/build/test. No new package version confirmed yet. Write tests after user reports version and build result.
- Phase 3.6 remains in progress; PR to dev only after tests and CI pass.

## 2026-12-12 — Phase 3.5: successful verification
- User confirmed both /health/live and /health/ready return Healthy and tests pass. Phase 3.5 happy-path verification complete; database-down behavior (live 200, ready 503) not explicitly confirmed.
- Exact final central package pins, local dotnet-ef version and CI result have not been independently confirmed; proposed version alignment remains recorded above.
- Continue Phase 3.6 on feature/initialize-persistence. Await exact Testcontainers.PostgreSql version before writing integration tests. Commit/push status not explicitly confirmed.

## 2026-12-12 — Phase 3.6.3: first database integration test
- User confirmed Testcontainers.PostgreSql requested and resolved version 4.17.0 in PersonalOS.IntegrationTests (net10.0). Other reported direct references: coverlet.collector 10.1.1, Microsoft.NET.Test.Sdk 18.13.0, Microsoft.OpenApi 2.7.5, xunit 2.9.3, xunit.runner.visualstudio 4.0.2.
- Proposed test: Planner/Persistence/PlannerDbContextTests.cs, xUnit v2 IAsyncLifetime, PostgreSqlBuilder("postgres:18"), temporary test-only credentials, start/dispose container, use Npgsql and PlannerDbContext.Database.CanConnectAsync. No schema or migration validation yet.
- Run dotnet test tests/PersonalOS.IntegrationTests --logger "console;verbosity=detailed" with Docker active. Test implementation and result pending; direct Infrastructure project reference and final EF package pins not independently verified.
- Continue feature/initialize-persistence; commit after successful test, then verify CI.

## 2026-12-12 — Phase 3 validation and Phase 4 planning
- User confirmed all PR validation items, including Testcontainers, CI and database outage/recovery health checks (live 200, ready 503 when database stopped). Phase 3 validation complete; PR merge not explicitly confirmed.
- New documentation rule: maintain REPOSITORY_README.md separately from private chat README.md; copy public README content to repository root and update it with each project change.
- Phase 4.1 proposed: PlannerTask with Guid Id, Title, optional Description, status Pending/InProgress/Completed/Cancelled, priority Low/Normal/High/Urgent, optional DateOnly DueDate, DateTimeOffset CreatedAt and optional UpdatedAt/CompletedAt. Domain rules and transitions pending approval. No new code or migration yet.
- Branch feature/planner-task-domain from dev after Phase 3 PR merge. Next: implement approved domain model and unit tests. No package changes proposed.

## 2026-12-12 — Phase 4.2: approved Planner domain model
- User approved the initial model, including optional DateOnly DueDate; changes may be made later as needed.
- Proposed implementation: Tasks/PlannerTask.cs, PlannerTaskStatus.cs, PlannerTaskPriority.cs in Planner.Domain. Private setters, static Create factory, Guid identity, UTC timestamps, nonblank trimmed title, defined priority validation.
- Transitions: Pending → InProgress → Completed; Pending or InProgress → Cancelled. Completed and Cancelled are terminal for now. Direct completion and reopening deferred. Editing methods deferred to next step.
- No new dependencies or database migrations. Build and tests pending; Phase 3 merge and new branch creation not explicitly confirmed.
- Public repository README updated to describe the proposed domain model, with implementation status explicitly pending. Next: verify build and add domain unit tests.

## 2026-12-13 — Phase 4.3: domain behavior and unit tests
- Proposed Update method for active PlannerTask instances, validating title and priority before mutation; completed/cancelled tasks remain immutable. UTC UpdatedAt is set on successful update.
- Add UnitTests project reference to Planner.Domain and Planner/Tasks/PlannerTaskTests.cs using existing xUnit 2.9.3. Proposed tests cover defaults, invalid title/priority, start, completion, cancellation, update and rejected transitions. No new packages or database changes.
- Run unit tests separately, then solution build/test with Docker active. Phase 4.2 and 4.3 build/test and commits not explicitly confirmed. Continue feature/planner-task-domain; next EF Core entity configuration after validation.

## 2026-12-13 — Phase 4.4: EF Core entity configuration
- User confirmed previous code pushed and CI passed; local Testcontainers still fails with DockerUnavailableException despite Docker CLI working and attempts to select desktop-linux and set DOCKER_HOST. Root cause unresolved; deferred by user. Do not disable tests or weaken CI. Local full suite remains unverified.
- Proposed PlannerTaskConfiguration and DbSet<PlannerTask> Tasks in PlannerDbContext; existing assembly configuration discovery and planner schema retained. Table tasks, application-generated Guid, string enums (20 chars), date-only due date, UTC timestamps, indexes on DueDate and Status.
- Proposed domain constants MaxTitleLength=200 and MaxDescriptionLength=4000, shared validation in Create and Update, configuration references constants. Add unit tests for length boundaries. No new packages. Build/CI pending; migration deferred to Phase 4.5. Continue feature/planner-task-domain.

## 2026-12-13 — Phase 4.5: initial database migration
- Phase 4.4 code pushed and CI successful per user. Earlier StackOverflow in ValidateDetails diagnosed as recursive validation; exact local fix not inspected. Local Testcontainers issue remains open.
- Continue feature/planner-task-domain; no new dependencies. Restore local EF tool and verify version. Generate InitialPlannerSchema in Planner.Infrastructure/Persistence/Migrations using PlannerDbContext and PersonalOS.Api startup project in Development. Review generated SQL before applying to local PostgreSQL. Verify planner.tasks and planner.__EFMigrationsHistory.
- Commit generated migration, designer and model snapshot together. Migration creation/application and local database verification are pending. Do not automatically migrate on API startup. Next: application use cases after verification.

## 2026-12-13 — Phase 4.6.1: Create Task application use case
- User confirmed Phase 4.5 push and CI success. Local migration application and table inspection not separately confirmed; local Testcontainers issue remains open.
- Continue feature/planner-task-domain. Proposed lightweight CQRS/Vertical Slice without MediatR or new packages. Application defines IPlannerTaskRepository.Add, IPlannerUnitOfWork.SaveChangesAsync, CreateTaskCommand and CreateTaskCommandHandler.HandleAsync returning the created Guid after persistence.
- Infrastructure implements PlannerTaskRepository, PlannerDbContext implements IPlannerUnitOfWork through inherited SaveChangesAsync, and scoped DI shares the same context. Handler registration temporarily resides in Infrastructure; separate Application registration may follow.
- Build, unit/architecture tests and CI pending. No new migration or HTTP endpoint. Next: read use cases, then update and lifecycle commands, application tests and REST endpoints.

## 2026-12-13 — Phase 4.6.2: Get Task and Get Tasks
- User confirmed Phase 4.6.1 CI success. Continue feature/planner-task-domain; no new dependencies or migration.
- Proposed PlannerTaskDto, GetTaskQuery and GetTasksQuery with handlers; extend repository with read-only DTO queries. EF Core uses AsNoTracking, server-side projection, descending CreatedAt then Id ordering, cancellation tokens and offset pagination. Default page 1, size 20, maximum 100; reject invalid or overflowing offsets. Missing task returns null. Register both handlers as scoped services.
- Pagination has no total count and concurrent inserts can shift pages; revisit if needed. Build/test/CI for this step pending. Local Testcontainers issue remains open; local migration application not separately verified. Next: Update Task.

## 2026-12-13 — Phase 4.6.3: Update Task
- User confirmed Phase 4.6.2 CI success. Continue feature/planner-task-domain.
- Proposed GetForUpdateAsync repository method returns a tracked Domain entity; UpdateTaskCommand and scoped UpdateTaskCommandHandler invoke existing domain validation and save through the shared unit of work. Return false for missing task, true after successful save; domain exceptions propagate until presentation error mapping is implemented.
- No new dependencies, migration or HTTP endpoint. Concurrent updates are not yet protected by an optimistic concurrency token; revisit before production. Build/test/CI pending; local Testcontainers issue remains open. Next: lifecycle commands.

## 2026-12-13 — Phase 4.6.4: lifecycle commands
- User confirmed Phase 4.6.3 CI success. Continue feature/planner-task-domain.
- Proposed StartTask, CompleteTask and CancelTask commands and scoped handlers. Each loads a tracked entity through GetForUpdateAsync, returns false if missing, invokes the corresponding domain method and saves through IPlannerUnitOfWork. Invalid transitions propagate domain exceptions; HTTP error mapping is deferred to presentation.
- No new dependencies, migration or endpoints. Optimistic concurrency remains deferred; local Testcontainers issue remains open. Build/test/CI for this step pending. Next: application unit tests.

## 2026-12-13 — Phase 4.6.5: application unit tests (part 1)
- User confirmed lifecycle command CI success. Continue feature/planner-task-domain.
- Proposed NSubstitute as a test-only dependency in PersonalOS.UnitTests; exact resolved version pending user confirmation and central package record. Add direct reference to Planner.Application.
- First tests cover CreateTask handler success, repository Add and unit-of-work SaveChangesAsync interactions, and rejection of invalid title without persistence. Remaining query/update/lifecycle handler tests are planned, not implemented in this step.
- Run filtered CreateTaskCommandHandlerTests and full unit suite; no Docker or migration required for these tests. Build/test/CI pending. Local Testcontainers and optimistic concurrency remain open.

## 2026-12-13 — Phase 4.6.5: application unit tests (part 2)
- User confirmed part 1 CI success and supplied the complete central package baseline below. This supersedes earlier unconfirmed version suggestions; it is a record of declared versions, not an independent security audit or transitive dependency inventory.
- Proposed remaining query, update and lifecycle handler tests: 29 additional cases, 31 total including Create Task. Lifecycle cases grouped in a single parameterized test class. No new packages or migration. Build/test/CI pending. Local Testcontainers and optimistic concurrency remain open; local migration application not separately confirmed.
- Continue feature/planner-task-domain. Next: REST API after successful CI.

### Confirmed central package baseline

```text
coverlet.collector 10.1.1
Microsoft.EntityFrameworkCore 10.0.10
Microsoft.EntityFrameworkCore.Design 10.0.10
Microsoft.Extensions.DependencyInjection.Abstractions 10.0.10
Microsoft.Extensions.Diagnostics.HealthChecks 10.0.10
Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 10.0.10
Microsoft.NET.Test.Sdk 18.13.0
Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0
NSubstitute 6.2.0
Scalar.AspNetCore 3.4.4
System.Security.Cryptography.Pkcs 10.0.13
Testcontainers.PostgreSql 4.17.0
xunit 2.9.3
xunit.runner.visualstudio 4.0.2
Microsoft.AspNetCore.OpenApi 10.0.0
Microsoft.OpenApi 2.7.5
```

## 2026-12-13 — Phase 4.7.1: REST API contracts and controller
- User confirmed Phase 4.6.5 part 2 CI success. All seven application handlers now have unit tests (31 proposed cases; exact CI count not independently inspected). Continue feature/planner-task-domain.
- Proposed CreateTaskRequest and UpdateTaskRequest positional records with DataAnnotations, and TasksController in Planner.Presentation. Use URL version prefix /api/v1/planner/tasks. POST returns 201 and named GET route Location; GET list and single return 200, missing single returns 404; PUT returns 204 or 404. Existing application DTO is the response contract for now. Use existing module registration and MapControllers. No new package, direct project reference or migration required.
- Add null guards for public controller parameters if needed by strict analyzers; use existing transitive Domain reference without changing architecture rules. Test locally through Scalar after applying migration. Lifecycle endpoints, exception mapping and API integration tests remain pending. Invalid pagination/domain errors can currently produce 500; do not expose this unauthenticated API publicly. Build, manual API validation and CI pending. Local Testcontainers and optimistic concurrency remain open.

## 2026-12-13 — Phase 4.7.2: global exception handling
- User confirmed Phase 4.7.1 CI success; manual Scalar verification not separately confirmed. Continue feature/planner-task-domain.
- New standing rule: maintain English docs/TECHNOLOGIES.md at every step; distinguish implemented practices from pending/planned ones. Private chat rules updated.
- Proposed PlannerTaskStateException deriving from InvalidOperationException; replace state-related exceptions in Update, Cancel and EnsureStatus, and update exact-type xUnit assertions. Register module-specific IExceptionHandler and host AddProblemDetails/UseExceptionHandler. Map only known state conflicts to 409; unexpected failures remain 500. Validate pagination with Range and overflow check. No new packages or migration.
- Ensure whitespace/length/enum request validation yields 400; do not globally map arbitrary ArgumentException or InvalidOperationException to client errors. Build/test/CI and manual HTTP verification pending. Local Testcontainers, optimistic concurrency and authentication remain open. Next: lifecycle endpoints.

## 2026-12-14 — Phase 4.7.2: exception assertion correction
- User reported three failing assertions: CompleteShouldRejectPendingTask and StartShouldRejectCancelledTask still expect InvalidOperationException; HandleShouldRejectInvalidTitle incorrectly expects PlannerTaskStateException. Update state-related assertions to PlannerTaskStateException only; retain ArgumentException for whitespace title and ArgumentOutOfRangeException for invalid priority/pagination. xUnit exact-type assertions are intentional. No package or schema changes. Retest and CI pending; do not advance until green.

## 2026-12-14 — Phase 4.7.3: lifecycle HTTP endpoints
- User confirmed Phase 4.7.2 CI success after exception assertion corrections. Manual HTTP verification remains unconfirmed. Continue feature/planner-task-domain.
- Add POST /api/v1/planner/tasks/{id}/start, /complete and /cancel to TasksController, using existing handlers and cancellation tokens. Return 204 on success, 404 for missing tasks and 409 via typed domain exception handling for invalid transitions. Document response types in OpenAPI.
- Action endpoints intentionally model business operations; repeated successful transitions are not guaranteed to return success. No new dependencies or migration. Build, CI and manual Scalar verification pending. Next: 4.7.4 OpenAPI and Scalar validation. Authentication, optimistic concurrency and local Testcontainers remain open.

## 2026-12-14 — Phase 4.7.4: OpenAPI and Scalar validation
- User reports everything works and CI is active after the earlier Completed → Start HTTP 500 report. Treat as user-reported resolution; exact root cause and individual HTTP results not independently verified.
- Proposed camelCase string enum JSON serialization with integer values disabled, response metadata for 400/409/500, and manual verification of all seven endpoints and OpenAPI schemas. This is a breaking JSON contract change from numeric enums; no package or migration changes. Continue feature/planner-task-domain.
- Verify actual 409 response, invalid input responses, Location header, and schema before advancing to 4.8 integration tests. Authentication, optimistic concurrency and local Testcontainers remain open.

## Phase 4.8.1 — API integration test infrastructure
- User confirmed Phase 4.7.4 CI success; full manual checklist not independently confirmed. Continue feature/planner-task-domain.
- Proposed Microsoft.AspNetCore.Mvc.Testing 10.0.10 (resolved version pending confirmation), public partial Program, WebApplicationFactory with Testing environment and isolated PostgreSQL connection configuration, xUnit v2 IAsyncLifetime fixture, real EF migrations, and three HTTP smoke tests. Verify test configuration never targets the development database.
- Build and CI pending; local Docker/Testcontainers issue remains open. Next: task management HTTP tests.

## 2026-12-15 — Phase 4.8.1: CI troubleshooting
- CA1001 addressed by implementing IAsyncDisposable explicitly alongside xUnit v2 IAsyncLifetime, forwarding disposal to the existing Task-returning method.
- CI reports 45 passing unit tests and three failing API smoke tests. Program.cs line 31 throws because the Planner connection string is missing during startup, before fixture migrations run.
- Proposed overriding WebApplicationFactory.CreateHost and supplying the isolated container connection string through ConfigureHostConfiguration before host startup. Verification pending; do not use development credentials or bypass startup validation. Confirm actual package version and rerun CI before proceeding.

## 2026-12-15 — Phase 4.8.2: Task management HTTP tests
- User confirmed CI success after early host configuration fix; Phase 4.8.1 complete. Resolved MVC Testing package version still unconfirmed.
- Proposed six HTTP tests in PlannerTaskManagementTests.cs: create with Location and string enums, get by ID, paginated list, update with persisted values, missing GET and missing PUT. Use JsonElement to inspect public wire contract and create independent task data where needed. Class fixture shares an isolated database; list test checks page size, not ordering or full pagination correctness. No new package, migration or branch. Build and CI pending. Next: 4.8.3 lifecycle tests.

## 2026-12-16 — Phase 4.8.3: Lifecycle HTTP integration tests
- User confirmed Phase 4.8.2 CI success. Continue feature/planner-task-domain.
- Proposed PlannerTaskLifecycleTests.cs with 15 parameterized scenarios: four valid transitions (204), eight invalid transitions (409 with ProblemDetails), and three missing-task actions (404). Verify persisted status and timestamps through GET, including unchanged timestamps after rejected transitions.
- Each scenario creates its own task through HTTP; no new dependencies or migrations. Build and CI pending. Local Testcontainers issue and exact MVC Testing package version remain unconfirmed. Next: 4.8.4 validation and error handling tests.

## 2026-12-16 — Phase 4.8.4: Validation and error handling
- User confirmed Phase 4.8.3 CI success. Continue feature/planner-task-domain.
- Proposed PlannerTaskValidationTests.cs: 18 cases covering invalid titles, length limits, missing title, invalid string/numeric priority, invalid date, malformed JSON, pagination bounds and overflow, invalid update, and updates to completed/cancelled tasks. Assert HTTP 400/409 and ProblemDetails; verify rejected updates leave persisted values unchanged.
- No new packages or migrations. Build and CI pending. Exact MVC Testing package version and local Testcontainers status remain unconfirmed. Next: 4.8.5 final CI and pull request.

## 2026-12-16 — Phase 4.8.5: Final CI and pull request
- User confirmed Phase 4.8.4 CI success. Initial Planner backend implementation and test stages complete; PR and merge remain pending.
- Open PR from feature/planner-task-domain to dev, verify PR CI, squash merge and delete feature branch. Keep main unchanged for now.
- Before merge verify clean working tree, migrations, secrets exclusion, documentation and resolved MVC Testing package version. Local macOS Testcontainers issue, authentication/authorization and optimistic concurrency remain open. Next: Phase 5 native iOS after merge.

## 2026-12-16 — Phase 5.1: iOS initialization
- Developer reports pull completed and CI successful following the backend PR workflow; proceed from dev. Merge assumed from this report, not independently inspected.
- Proposed branch feature/initialize-ios. Inspect installed Xcode, Swift, selected developer directory, simulator availability and macOS version before creating the project.
- Proposed native SwiftUI iPhone app PersonalOS under apps/ios, iOS 18 minimum, Swift Testing and XCTest UI tests, no initial storage template or nested Git repository. Bundle identifier and deployment target are provisional. Toolchain versions and project creation pending.
- Phase 5 roadmap: initialization, feature-based architecture, networking, planner UI, backend integration, local persistence/synchronization, testing and CI. Offline-first design remains to be finalized.

## 2026-12-16 — Phase 5.1.2: Xcode project creation
- Developer reports Xcode 27.3 (27C47), macOS 27.2.1 (26B131), selected developer directory `/Applications/Xcode.app/Contents/Developer`, and iOS 27.3 simulator runtime listed. No booted simulator shown. Swift version pending. Values recorded as reported, not independently verified.
- Create native iOS App template PersonalOS in apps/ios, SwiftUI, Swift, Swift Testing and XCTest UI tests, no storage or CloudKit, no nested Git repository. Proposed bundle ID com.shahedmahmoudi.PersonalOS and minimum iOS 18.0. Use feature/initialize-ios from dev.
- First simulator run and actual generated project structure pending. Verify available devices, Swift version and deployment target before committing.

## 2026-12-16 — Phase 5.1.2: Swift version and project inspection
- Developer reports Apple Swift 6.4.4 (swiftlang-6.4.4.3.6), swift-driver 1.168.6, clang 2100.5.3.3, target arm64-apple-macosx27.2.0. Screenshot shows generated SwiftUI app and test targets, Hello world preview (paused), and iPhone 18 Pro Max selected. Actual simulator run not yet confirmed.
- Locate target General deployment settings or Build Settings > iOS Deployment Target (IPHONEOS_DEPLOYMENT_TARGET); proposed iOS 18.0 remains unverified.
- Screenshot shows main in Xcode. Verify git root, current branch and status before committing; possible nested repository or wrong branch, not yet established.


## 2026-12-17 — Phase 5.1.3: Project configuration and first commit
- Nested Git repository was identified; the developer subsequently confirmed the main monorepo root, feature/initialize-ios branch, untracked apps/ directory, and corrected Xcode branch display. Backup relocation and absence of all nested .git directories were not independently verified.
- Proposed app settings: iOS 18.0 minimum, iPhone, marketing version 0.1.0, build 1, Swift 6 language mode, bundle identifier com.shahedmahmoudi.PersonalOS. Verify actual settings and compatibility before commit.
- Review root .gitignore and tracked Xcode project files; run simulator build with xcodebuild and CODE_SIGNING_ALLOWED=NO, then run app and template tests in Xcode. Verify staged files before first commit. No new dependencies. Build, simulator execution, tests, commit and push pending. Next: iOS CI setup and architecture.

## 2026-12-17 — Phase 5.1.4: iOS CI (proposed)
- Add `.github/workflows/ios-ci.yml` on `feature/initialize-ios`. GitHub's official runner image release dated 2026-12-16 lists Xcode 27.3 (27C47), iOS simulator SDK 27.3, and the `xcode-27` ARM64 runner label.
- Workflow: push to main/dev/feature/**/fix/** (branch patterns individually), PR to main/dev, iOS path filters, manual dispatch, read-only contents permission, per-ref concurrency cancellation, 30-minute timeout, checkout v4, explicit Xcode 27.3 selection, dynamic iPhone UDID selection from iOS 27.3 runtime, xcodebuild test with simulator signing disabled, upload-artifact v4 with seven-day retention.
- Runner image availability, simulator inventory, shared scheme, actual build/test results and workflow execution remain unverified in the repository. No new application packages. Do not require path-filtered checks globally until branch protection strategy is resolved.
- Sources: https://github.com/actions/runner-images/releases and https://blog.github.com/changelog/2026-10-15-xcode-27-runner-image-generally-available/.
