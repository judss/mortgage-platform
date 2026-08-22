# ADR-003: Keep Controllers in the API Layer

## Status

Accepted

## Context

The mortgage platform is implemented as a modular monolith with clear separation between business capabilities such as:

- Mortgages
- Customers
- Documents
- Notifications
- Payments

Each module owns its application logic, domain model, and infrastructure concerns.

A decision is required about where ASP.NET Core controllers should live.

Two main options were considered:

1. Controllers live inside each business module.
2. Controllers live centrally in the `MortgagePlatform.Api` project.

Placing controllers inside modules would increase feature cohesion because each module would own its full vertical slice, including its HTTP endpoints.

However, it would also introduce direct ASP.NET Core MVC dependencies into each business module.

The project aims to keep HTTP and transport-specific concerns separate from business and application logic where practical.

## Decision

ASP.NET Core controllers will live in the `MortgagePlatform.Api` project.

The API project will act as the application's presentation layer and composition root.

Controllers will be grouped by business capability.

For example:

```text
MortgagePlatform.Api/
└── Controllers/
    ├── Mortgages/
    │   └── MortgageApplicationsController.cs
    ├── Customers/
    ├── Documents/
    └── Payments/
```

Controllers will remain thin.

Their responsibilities will be limited to concerns such as:

- HTTP routing
- Request binding
- Authentication and authorization
- HTTP status codes
- Translating transport requests into application commands
- Returning application results as HTTP responses

Business rules will not be implemented in controllers.

The expected dependency direction is:

```text
MortgagePlatform.Api
        |
        v
Module Application Layer
        |
        v
Module Domain Layer
```

Business modules must not reference `MortgagePlatform.Api`.

## Rationale

Keeping controllers in the API project establishes a clear separation between:

```text
Transport concerns
        |
        v
Application use cases
        |
        v
Domain behaviour
```

This keeps module application and domain code independent of ASP.NET Core MVC.

The business modules can therefore evolve without depending directly on:

- `ControllerBase`
- MVC attributes
- HTTP status codes
- HTTP routing
- Request-specific models
- ASP.NET filters

This also makes the dependency direction between the host and the modules explicit.

## Consequences

### Positive

This approach provides:

- Clear separation between HTTP concerns and business logic
- Framework-independent domain and application layers
- A single, obvious presentation layer
- Explicit dependency direction
- Centralised configuration of HTTP concerns such as authorization, filters, versioning, and exception handling
- Easier testing of application logic without HTTP infrastructure

Controllers can also be organised by module so that the API project does not become an unstructured collection of endpoints.

### Negative

The API project must know the public application contracts of each module.

As the number of modules grows, the API project will contain controllers for many different business capabilities.

The HTTP representation of a business capability is physically separated from the module that implements that capability.

This may provide slightly less feature cohesion than placing presentation code directly inside each module.

## Boundary Rules

Controllers must:

- Depend on application-layer contracts rather than domain internals where possible
- Remain thin
- Contain no business rules
- Avoid direct database access
- Avoid direct use of module infrastructure implementations
- Avoid exposing domain entities directly as HTTP contracts where dedicated response models are more appropriate

Modules must:

- Not reference `MortgagePlatform.Api`
- Not depend on ASP.NET Core MVC
- Expose explicit application-level contracts for use by the presentation layer

## Future Considerations

If the application grows significantly or modules are extracted into independently deployed services, each service may gain its own presentation layer.

At that point, controllers could move alongside the extracted module without changing the module's domain or application architecture.

The current decision therefore optimises for clear separation within the modular monolith while preserving a path toward future service extraction.

## Guiding Principle

**The API owns transport concerns. Business modules own business behaviour.**

Controllers should translate HTTP interactions into application use cases without allowing HTTP concerns to leak into the domain.