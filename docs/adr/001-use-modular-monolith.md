# ADR-001: Use a Modular Monolith

## Status

Accepted

## Context

The mortgage platform contains several distinct business capabilities, including:

- Customers
- Mortgages
- Documents
- Notifications
- Payments

These capabilities should have clear boundaries and should be able to evolve independently.

A microservices architecture could provide strong isolation between these capabilities, but it would also introduce additional complexity around:

- Deployment
- Networking
- Service discovery
- Distributed tracing
- Message delivery
- Data consistency
- Local development
- Infrastructure management

At the current scale of the project, those costs are not justified.

A traditional monolith would be simpler to deploy, but without strong internal boundaries it could become tightly coupled and difficult to maintain.

## Decision

The initial architecture will be a **modular monolith**.

The application will be deployed as a single process, but the codebase will be divided into explicit business modules.

Each module will:

- Own its business logic
- Own its data access
- Expose only explicitly defined contracts
- Avoid directly accessing another module's internal implementation
- Avoid exposing domain entities outside its boundary

Dependencies between modules will be kept deliberate and minimal.

Where appropriate, modules may communicate through:

- Explicit application contracts for synchronous interactions
- Domain or integration events for asynchronous-style interactions

The internal architecture should allow a module to be extracted into a separate service later if there is a genuine requirement.

## Consequences

### Positive

The system remains relatively simple to:

- Develop
- Test
- Debug
- Deploy
- Run locally

At the same time, clear module boundaries encourage:

- Low coupling
- High cohesion
- Clear ownership
- Independent evolution of business capabilities
- Easier future extraction into services

The architecture avoids paying the operational cost of distributed systems before that complexity is required.

### Negative

Modules cannot be:

- Deployed independently
- Scaled independently
- Isolated at the process level

The architecture also relies on engineering discipline to prevent module boundaries from being bypassed.

Without automated checks and code review, the application could gradually become tightly coupled.

## Future Considerations

A module may be considered for extraction into a separate service if there is a demonstrated requirement such as:

- Independent scaling
- Independent deployment
- Different availability requirements
- A clearly separate team ownership boundary
- Heavy background processing
- A requirement for stronger fault isolation

Extraction should be driven by an actual requirement rather than by a preference for microservices.

## Guiding Principle

**Start simple, maintain clear boundaries, and allow the architecture to evolve when requirements justify additional complexity.**