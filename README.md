# Mortgage Platform

A portfolio project demonstrating pragmatic architecture and engineering practices in a modern .NET mortgage application platform.

The focus of this project is not simply implementing features, but demonstrating the architectural decisions, trade-offs, testing strategies, and engineering practices involved in building a maintainable backend system.

## Goals

The project is being built to explore and demonstrate:

- Modular monolith architecture
- Domain-driven design principles
- Clean module boundaries
- REST API design
- Synchronous and asynchronous communication patterns
- Domain events
- PostgreSQL and Entity Framework Core
- Automated testing
- CI/CD with GitHub Actions
- Secure configuration and secrets management
- Observability and structured logging
- Resilient external API integrations

The guiding principle is to **keep the architecture as simple as possible while maintaining clear boundaries, testability, and maintainability**.

Complexity is introduced only where there is a requirement that justifies it.

## Architecture

The application begins as a **modular monolith**.

Business capabilities are separated into explicit modules while remaining within a single deployable application.

Planned business capabilities include:

- Mortgages
- Customers
- Documents
- Notifications
- Payments

Each module is intended to own its domain logic and data access and expose explicit contracts rather than exposing its internal domain model.

The architecture is designed so that modules could later be extracted into independently deployed services if a genuine business, scaling, or operational requirement justified doing so.

Detailed architectural decisions are documented in:

```text
docs/
├── architecture/
│   └── overview.md
└── adr/
    ├── 001-use-modular-monolith.md
    └── 002-service-communication.md
```

## Current Implementation

The first vertical slice focuses on the mortgage application lifecycle.

Currently implemented:

- Mortgage application domain model
- Domain invariants
- Draft mortgage application creation
- Mortgage application submission
- Domain events
- Create mortgage application use case
- Repository abstraction
- PostgreSQL persistence using Entity Framework Core
- Database migrations
- OpenAPI documentation
- Scalar interactive API reference
- NUnit tests
- Docker-based local PostgreSQL
- Automated build and test pipeline using GitHub Actions
- Build warnings treated as errors

## Mortgage Application Lifecycle

The planned mortgage application lifecycle is:

```text
Draft
  |
  | Submit
  v
Submitted
  |
  | Begin Review
  v
InReview
  |
  +----> Accepted
  |
  +----> Rejected
  |
  +----> AwaitingCustomerInformation
                    |
                    | Information Provided
                    v
                 InReview
```

Domain entities control state transitions rather than exposing public setters.

This allows business invariants to be enforced by the domain regardless of whether it is invoked by an API endpoint, background process, message consumer, or another application component.

## Communication Strategy

Communication mechanisms are selected based on the requirements of each interaction rather than applying a single communication style everywhere.

### Synchronous Communication

Synchronous communication is appropriate when an immediate response is required before processing can continue.

Within the modular monolith, this can initially be implemented using explicit module contracts without introducing unnecessary network communication.

### Asynchronous Communication

Asynchronous communication is appropriate when something has happened and other parts of the system can react independently.

For example, submitting a mortgage application raises a:

```text
MortgageApplicationSubmitted
```

domain event.

Future capabilities such as Documents and Notifications could react to this without the Mortgages module knowing about their implementations.

The initial implementation uses domain events without introducing an external message broker prematurely.

If requirements later justify distributed communication, integration events and messaging infrastructure such as a message broker can be introduced without coupling the domain model directly to the transport technology.

See `docs/adr/002-service-communication.md` for the reasoning behind this approach.

## Technology

The current technology stack includes:

- .NET 10
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- Npgsql
- NUnit
- OpenAPI
- Scalar
- Docker / Docker Compose
- GitHub Actions

## Project Structure

```text
mortgage-platform/
├── .github/
│   └── workflows/
│       └── ci.yml
│
├── docs/
│   ├── architecture/
│   └── adr/
│
├── src/
│   ├── MortgagePlatform.Api/
│   │
│   └── Modules/
│       └── Mortgages/
│           └── MortgagePlatform.Modules.Mortgages/
│               ├── Application/
│               ├── Domain/
│               └── Infrastructure/
│
├── tests/
│   └── MortgagePlatform.Api.Tests/
│
├── Directory.Build.props
├── docker-compose.yml
├── Makefile
└── MortgagePlatform.sln
```

## Running Locally

### Prerequisites

Install:

- .NET 10 SDK
- Docker
- Make

### Environment Configuration

Copy the example Docker environment configuration:

```bash
cp .env.example .env
```

Update `.env` with your local PostgreSQL credentials.

The `.env` file is intentionally excluded from source control.

For example:

```env
POSTGRES_DB=mortgage_platform
POSTGRES_USER=postgres
POSTGRES_PASSWORD=your-local-password
```

Docker Compose uses these values when creating the local PostgreSQL instance.

### Application Secrets

The ASP.NET Core application uses .NET User Secrets for local sensitive configuration rather than storing credentials in `appsettings.json`.

Initialize user secrets if required:

```bash
dotnet user-secrets init \
  --project src/MortgagePlatform.Api
```

Configure the local database connection:

```bash
dotnet user-secrets set \
  "ConnectionStrings:Mortgages" \
  "Host=localhost;Port=5432;Database=mortgage_platform;Username=postgres;Password=your-local-password" \
  --project src/MortgagePlatform.Api
```

User secrets and `.env` files are local development mechanisms only.

A deployed environment should obtain secrets from an appropriate external secret store rather than source control.

## Developer Commands

Common development operations are exposed through the repository `Makefile`.

To see the available commands:

```bash
make help
```

| Command | Description |
| --- | --- |
| `make dev` | Start PostgreSQL, apply migrations, and run the API |
| `make run` | Run the API |
| `make build` | Build the solution |
| `make test` | Run all automated tests |
| `make db-up` | Start PostgreSQL |
| `make db-down` | Stop PostgreSQL |
| `make db-update` | Apply pending Entity Framework Core migrations |
| `make help` | Display available developer commands |

The Makefile provides a consistent interface over the underlying .NET, Docker, and Entity Framework tooling.

### Start the Development Environment

Once local configuration has been created:

```bash
make dev
```

This performs the normal development startup sequence:

```text
Start PostgreSQL
       |
       v
Apply EF Core migrations
       |
       v
Start ASP.NET Core API
```

## API Documentation

While running in the Development environment, OpenAPI documentation is generated by ASP.NET Core.

An interactive API reference is provided using Scalar.

The current API includes the beginning of the mortgage application vertical slice, including:

```text
POST /mortgage-applications
```

which creates a new mortgage application in the `Draft` state.

## Database

PostgreSQL is used for relational persistence.

The Mortgages module owns its own database schema:

```text
mortgage_platform
└── mortgages
    └── MortgageApplications
```

This provides explicit data ownership while retaining the operational simplicity of a single database for the modular monolith.

Database access is implemented using Entity Framework Core and Npgsql.

The application layer depends on a repository abstraction rather than directly depending on Entity Framework Core.

## Testing

Run the complete test suite with:

```bash
make test
```

or directly:

```bash
dotnet test
```

Tests currently cover domain behaviour including:

- Creation of valid mortgage applications
- Domain invariant enforcement
- Invalid identifiers
- Invalid requested loan amounts
- Mortgage application submission
- Invalid state transitions
- Domain event creation
- Application use-case behaviour

Additional integration and architecture tests will be introduced as the application grows.

## Warning-Free Builds

Build warnings are treated as errors across the solution using:

```text
Directory.Build.props
```

This ensures new projects automatically inherit the same build-quality standard.

A warning must therefore either be:

1. Fixed, or
2. Explicitly and intentionally suppressed with justification.

This prevents warnings from accumulating and becoming background noise within the codebase.

## Continuous Integration

GitHub Actions runs automatically for pushes and pull requests targeting `main`.

The current CI pipeline performs:

```text
Checkout repository
       |
       v
Setup .NET
       |
       v
Restore dependencies
       |
       v
Release build
       |
       v
Run automated tests
       |
       v
     Pass / Fail
```

Because warnings are treated as errors, the CI pipeline also enforces a warning-free build.

## Secrets Management

Secrets are deliberately kept outside source control.

Local development currently uses:

```text
Docker Compose
      |
      +----> .env
             (gitignored)

ASP.NET Core
      |
      +----> .NET User Secrets
             (outside repository)
```

Production credentials will not be stored in application configuration files or committed to the repository.

A production deployment would instead use an appropriate managed secret store.

## Architectural Decision Records

Significant architectural decisions are recorded as ADRs so that the reasoning behind the architecture is preserved alongside the implementation.

Current ADRs:

### ADR-001 — Use a Modular Monolith

The application begins as a modular monolith rather than introducing distributed-system complexity before it is required.

### ADR-002 — Service Communication Strategy

Communication is selected according to the requirements of the interaction:

- Synchronous when an immediate response is required
- Asynchronous when other capabilities can react independently to something that has happened

Technology choices such as message brokers are deliberately separated from the architectural requirement for asynchronous communication.

## Future Work

Potential future areas include:

- Complete mortgage application state transitions
- Customer module
- Document module
- Asynchronous integration events
- Message broker integration
- Notifications
- Authentication and authorization
- Structured logging
- Distributed tracing / correlation IDs
- API validation
- Rate limiting
- Resilient external API communication
- Payment integration
- Idempotency
- Integration tests
- Architecture tests
- Deployment pipeline
- Production hosting

These are intentionally introduced incrementally rather than being added upfront.

## Project Status

This project is under active development.

The architecture evolves alongside concrete requirements rather than attempting to predict and implement every future requirement upfront.

The overall principle is:

> **Start simple, maintain clear boundaries, automate quality checks, and introduce complexity only when there is a requirement that justifies it.**