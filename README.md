# Mortgage Platform

A portfolio project demonstrating pragmatic architecture and engineering practices in a modern .NET mortgage application platform.

The focus of this project is not simply implementing features, but demonstrating the architectural decisions, trade-offs, testing strategies and engineering practices involved in building a maintainable backend system.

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

The guiding principle is to **keep the architecture as simple as possible while maintaining clear boundaries, testability and maintainability**.

Complexity is introduced only where there is a requirement that justifies it.

## Architecture

The application begins as a **modular monolith**.

Business capabilities are separated into explicit modules while remaining within a single deployable application.

Initial modules include:

- Mortgages
- Customers
- Documents
- Notifications
- Payments

Each module owns its domain logic and data access and exposes explicit contracts rather than exposing its internal domain model.

The architecture is designed so that modules could later be extracted into independently deployed services if a genuine business, scaling or operational requirement justified doing so.

More detailed architectural decisions are documented in:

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
- Mortgage application state transitions
- Domain events
- Create mortgage application use case
- Repository abstraction
- PostgreSQL persistence using Entity Framework Core
- OpenAPI documentation
- Scalar API interface
- NUnit tests
- Automated build and test pipeline using GitHub Actions

## Mortgage Application Lifecycle

The initial lifecycle is:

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

Domain entities control these state transitions rather than exposing public setters, preventing invalid transitions from being introduced accidentally.

## Communication Strategy

Communication mechanisms are selected based on the requirements of each interaction.

**Synchronous communication** is used where an immediate response is required to continue processing.

**Asynchronous communication** is used where other parts of the system can react independently to something that has happened.

For example, submitting a mortgage application raises a:

```text
MortgageApplicationSubmitted
```

domain event.

Future modules such as Documents and Notifications can react independently without the Mortgages module needing to know about their implementations.

See `docs/adr/002-service-communication.md` for the reasoning behind this decision.

## Technology

- .NET 10
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- Npgsql
- NUnit
- OpenAPI
- Scalar
- Docker
- GitHub Actions

## Running Locally

### Prerequisites

- .NET 10 SDK
- Docker

### Configuration

Copy the example environment configuration:

```bash
cp .env.example .env
```

Update `.env` with local PostgreSQL credentials.

The `.env` file is intentionally excluded from source control.

Application connection strings are stored using .NET User Secrets during local development rather than being committed to the repository.

### Start PostgreSQL

```bash
docker compose up -d
```

### Apply Database Migrations

```bash
dotnet ef database update \
  --project src/Modules/Mortgages/MortgagePlatform.Modules.Mortgages \
  --startup-project src/MortgagePlatform.Api \
  --context MortgagesDbContext
```

### Run the Application

```bash
dotnet run --project src/MortgagePlatform.Api
```

The interactive API documentation is available through Scalar while running in the Development environment.

## Testing

Run the complete test suite with:

```bash
dotnet test
```

The solution treats build warnings as errors to maintain a warning-free build.

## Continuous Integration

GitHub Actions runs automatically for pushes and pull requests to `main`.

The CI pipeline:

```text
Checkout
    |
    v
Setup .NET
    |
    v
Restore
    |
    v
Build
    |
    v
Test
```

A pull request cannot be considered healthy unless the application builds without warnings and all automated tests pass.

## Architectural Decision Records

Significant architectural decisions are documented as ADRs rather than existing only in the implementation.

Current decisions include:

- **ADR-001:** Use a Modular Monolith
- **ADR-002:** Service Communication Strategy

Additional ADRs will be introduced when the project encounters decisions significant enough to justify them.

## Project Status

This project is under active development.

The architecture is intentionally evolving alongside the requirements rather than attempting to design the entire system upfront.