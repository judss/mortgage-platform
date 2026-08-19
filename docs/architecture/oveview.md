# Mortgage Platform - Architecture Overview

## Purpose

MortgagePlatform is a sample mortgage application platform designed to demonstrate pragmatic backend architecture in .NET.

The project focuses on:

- Clear domain boundaries
- API design
- Synchronous and asynchronous communication
- Reliability and failure handling
- Security
- Testing
- Observability
- CI/CD
- Architecture that can evolve without unnecessary complexity

The initial implementation will be a **modular monolith**. Modules will have clearly defined boundaries so that individual modules could be extracted into separate services later if there is a genuine business or scaling requirement.

## Initial Business Flow

The first use case will be:

**A broker submits a mortgage application for a customer.**

At a high level:

1. A mortgage application is submitted through the API.
2. The customer is validated.
3. The mortgage application is created.
4. The application is persisted.
5. A `MortgageApplicationSubmitted` event is raised.
6. Other parts of the system can react independently.

For example:

- Documents may need to be generated.
- The customer may need to be notified.
- A credit assessment may need to begin.

The user should receive an immediate response confirming that the mortgage application was accepted. Work that does not need to complete before that response can happen asynchronously.

## Modules

### Customers

Owns customer information and customer lifecycle.

Responsibilities may include:

- Customer details
- Contact information
- Identity/KYC status

The Customers module does not contain mortgage-specific behaviour.

### Mortgages

Owns the mortgage application lifecycle.

Responsibilities may include:

- Creating mortgage applications
- Mortgage application status
- Requested loan amount
- Application business rules

This will be the primary module for the first vertical slice.

### Documents

Owns document generation and document metadata.

Document generation does not generally need to block mortgage submission, making it a good candidate for asynchronous communication.

### Notifications

Owns customer and broker notifications.

Examples:

- Application submitted
- Application status changed
- Documents ready

Notifications should generally happen asynchronously.

### Payments

Owns financial payment operations.

This module will later demonstrate:

- Idempotency
- Safe retries
- Auditability
- Third-party API integration

## Communication Principles

Communication style should be chosen based on the business requirement rather than applying one approach everywhere.

### Synchronous communication

Use synchronous request/response when the caller needs an immediate result in order to continue.

For example:

> Does this customer exist and are they eligible to submit an application?

### Asynchronous communication

Use events when something has happened and other modules can react independently.

For example:

> MortgageApplicationSubmitted

The Mortgages module should not need to know which modules are interested in that event.

This reduces coupling and allows new behaviour to be added without modifying the mortgage submission workflow.

## Architectural Principle

The overriding principle for this project is:

**Keep the architecture as simple as possible while maintaining clear boundaries, testability and maintainability.**

Complexity should be introduced only when there is a demonstrated requirement for it.