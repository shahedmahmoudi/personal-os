# Technologies & Modern Practices

A concise technical learning log for Personal OS. Updated at every development step.

## Backend and architecture

| Technology / practice | Purpose |
|---|---|
| .NET 10 LTS / ASP.NET Core | Modern cross-platform backend and HTTP APIs. |
| Modular Monolith | Independent business modules within one deployable application. |
| Clean Architecture | Keeps business logic independent of infrastructure. |
| Vertical Slice Architecture | Organizes code around individual use cases. |
| Lightweight CQRS | Separates commands from queries without a mediator library. |
| Rich Domain Model | Encapsulates business rules and state transitions. |
| Dependency Injection | Composes services with explicit dependencies and lifetimes. |
| C# records and primary constructors | Concise data contracts and dependency declarations. |
| Nullable reference types | Detects potential null-related errors at compile time. |
| Options pattern | Strongly typed configuration with startup validation. |
| REST controllers / URL versioning | Exposes versioned HTTP contracts. |
| DataAnnotations / ApiController | Validates incoming request models. |
| OpenAPI / Scalar | Documents and interactively explores API contracts. |
| CancellationToken | Supports cooperative cancellation of asynchronous operations. |

## Persistence

| Technology / practice | Purpose |
|---|---|
| PostgreSQL 18 | Relational database for persistent application data. |
| EF Core 10 / Npgsql | Object-relational mapping and PostgreSQL integration. |
| Schema isolation | Separates module-owned database objects. |
| EF Core migrations | Tracks and applies database schema changes. |
| Repository / Unit of Work | Encapsulates persistence and coordinates saving changes. |
| AsNoTracking / LINQ projection | Efficient read-only queries directly into DTOs. |
| Offset pagination / stable ordering | Retrieves bounded, consistently ordered result pages. |
| DateOnly / DateTimeOffset | Represents calendar dates and UTC timestamps explicitly. |

## Engineering and testing

| Technology / practice | Purpose |
|---|---|
| Docker Compose | Reproducible local database environment. |
| Liveness / readiness checks | Separates process health from dependency availability. |
| .NET User Secrets | Keeps local development credentials outside source control. |
| Central Package Management | Maintains NuGet versions in one shared file. |
| global.json / local .NET tools | Controls SDK selection and tool versions. |
| Directory.Build.props / analyzers | Shares build settings and enforces code quality. |
| xUnit / NSubstitute | Tests behavior and isolates service dependencies. |
| Parameterized tests | Exercises multiple scenarios with shared test logic. |
| Architecture tests | Enforces project dependency boundaries. |
| Testcontainers | Runs integration tests against disposable PostgreSQL instances. |
| GitHub Actions | Automates restore, build and test validation. |
| Simplified Git Flow / Conventional Commits | Structures branch integration and commit history. |
| Monorepo | Keeps application, backend, infrastructure and documentation together. |

## Error handling — CI passed

| Technology / practice | Purpose |
|---|---|
| IExceptionHandler | Centralizes handling of specific application errors. |
| Problem Details (RFC 9457) | Standardizes machine-readable HTTP error responses. |
| Typed domain exceptions | Distinguishes business conflicts from unexpected failures. |

## Planned, not yet implemented

Swift, SwiftUI, SwiftData, Swift Testing, optimistic concurrency, authentication and authorization. Offline-first synchronization remains a design candidate.

## Testing detail

- **Exact-type exception assertions (xUnit):** Verify the specific exception contract; `ThrowsAny` also accepts derived types. State conflicts and invalid inputs are tested separately.

## Current step — pending verification

- **Action-based REST endpoints:** Model business operations as explicit POST routes instead of arbitrary status updates.
- **OpenAPI response metadata:** Declares expected HTTP status codes and error schemas using `ProducesResponseType`.

## API contract validation — CI passed

- **String enum JSON serialization:** Uses readable camelCase enum names and rejects numeric enum inputs.
- **OpenAPI contract validation:** Checks route definitions, response schemas and status codes before client integration.
- **Scalar smoke testing:** Manually verifies HTTP behavior against the running development API.

## API integration testing — proposed

- **WebApplicationFactory / TestServer:** Hosts the real ASP.NET Core API in-process for HTTP tests.
- **xUnit class fixtures / IAsyncLifetime:** Share infrastructure within a test class and manage asynchronous setup and cleanup.
- **In-memory configuration overrides:** Inject isolated test settings without modifying production configuration.
- **EF Core MigrateAsync:** Applies real schema migrations to an isolated test database.
- **HTTP smoke tests:** Verify API startup, health endpoints and basic route availability.

- **Explicit interface implementation:** Bridges xUnit v2 Task-based cleanup and IAsyncDisposable ValueTask-based cleanup without duplicating resource-release logic.
- **Early host configuration (proposed):** Supplies test-specific settings before minimal-host startup reads required configuration. CI verification pending.

## Task management HTTP integration tests — proposed

- **Early host configuration:** CI success confirmed for isolated database configuration during API startup.
- **HTTP contract assertions:** Inspect public JSON property names, string enum values, status codes and Location headers independently of internal DTO types.
- **Persistence round-trip testing:** Verify updated values through a separate HTTP GET after a successful PUT.
- **Test data setup:** Create task data through the public API; avoid relying on test execution order. Shared class fixture database remains isolated from development.

## Lifecycle HTTP integration tests — proposed

- **State transition testing:** Verify allowed and rejected domain transitions through the public HTTP API.
- **Parameterized integration tests:** Use xUnit Theory and InlineData to cover the transition matrix without duplicating test logic.
- **Negative-path persistence assertions:** Read the resource before and after a rejected operation to verify status and timestamps remain unchanged.
- **ProblemDetails contract assertions:** Verify HTTP 409, application/problem+json and structured error fields.

Phase 4.8.2 CI success confirmed; lifecycle suite verification pending.

## Validation and error handling integration tests — proposed

- **Boundary value testing:** Exercise invalid lengths and pagination limits, including offset overflow.
- **Malformed JSON testing:** Send invalid JSON directly using StringContent to verify request rejection.
- **ProblemDetails validation:** Assert HTTP status, media type and structured validation errors.
- **Side-effect verification:** Check persisted state after rejected updates.
- **C# raw string literals:** Express JSON payloads without escaping quotation marks.

Phase 4.8.3 CI success confirmed; validation suite verification pending.

## Final backend integration

- **Squash merge:** Combine feature branch commits into one logical integration commit after successful pull request checks.
- **CI quality gate:** Verify the combined build and automated test suites before integrating a feature branch.

Phase 4.8.4 CI success confirmed by the developer; final PR and merge pending. Exact resolved Microsoft.AspNetCore.Mvc.Testing version remains unconfirmed.

## Phase 5 — Native iOS (planned)

- **Swift:** Statically typed language for native Apple applications.
- **SwiftUI:** Declarative UI framework with state-driven rendering.
- **Xcode:** Apple IDE and build, signing, simulator and debugging toolchain.
- **Swift Testing:** Modern Swift unit testing framework; XCTest remains useful for UI automation.
- **Swift Package Manager:** Dependency and package management for Swift.

Toolchain versions are pending confirmation; no iOS implementation is claimed yet. Backend integration pull and CI success reported by the developer.

### iOS toolchain baseline (developer-reported, 2026-12-16)

- Xcode 27.3, build 27C47; macOS 27.2.1, build 26B131; iOS simulator runtime 27.3. Swift version pending.
- **xcode-select:** Selects the active Apple developer toolchain.
- **simctl:** Command-line management and inspection of simulator devices.
- **Deployment target:** Minimum supported OS version, distinct from the SDK and simulator runtime. iOS 18.0 is proposed, not yet verified.
- **Bundle identifier:** Unique application identifier used for signing and app identity.

### Swift toolchain and deployment configuration
- Apple Swift 6.4.4, swift-driver 1.168.6 (developer-reported installed versions).
- `IPHONEOS_DEPLOYMENT_TARGET`: Xcode build setting defining the minimum supported iOS version, independent of the installed SDK. Proposed value: 18.0; verification pending.
- Code signing: digitally signs app builds using development identities; private keys remain outside Git.


### iOS project configuration (proposed, 2026-12-17)
- **Swift 6 language mode:** Enables Swift 6 language semantics and strict concurrency checking; distinct from the installed Swift 6.4.4 compiler version.
- **Marketing version / build number:** User-facing app version and internal build identifier; proposed initial values 0.1.0 and 1.
- **Xcode scheme:** Defines targets and settings for building, running and testing an app.
- **xcodebuild:** Command-line build and test tool, suitable for reproducible builds and CI. Simulator builds can disable code signing.
- **Monorepo hygiene:** Keep one Git repository, commit shared project configuration, and exclude developer-local metadata and signing secrets.
- Xcode branch synchronization corrected per developer; build, test and actual configuration verification pending.

### iOS continuous integration (2026-12-17, proposed)
- **GitHub-hosted Xcode runner:** `xcode-27` ARM64 image; release dated 2026-12-16 lists Xcode 27.3 (27C47) and iOS 27.3 SDK. Explicit toolchain selection reduces environment drift but runner images remain mutable.
- **Path filtering and concurrency:** Restrict workflow execution to relevant changes and cancel superseded runs for the same ref.
- **Least privilege:** Grant only read access to repository contents for build/test jobs.
- **Simulator discovery:** Use `simctl` JSON and a simulator UDID rather than a hard-coded device name.
- **XCResult artifacts:** Preserve structured Xcode test results for debugging failed CI runs; seven-day retention proposed.
- **Workflow dispatch:** Manual workflow execution once the workflow is present on the default branch.
- No new application dependencies; first CI run pending verification.
