# ADR-002: Service Communication Strategy

## Status

Accepted

## Context

The mortgage platform contains several business modules that need to communicate with each other.

Different interactions have different requirements.

Some operations require an immediate response before processing can continue. Other operations represent something that has already happened and allow other parts of the system to react independently.

Using synchronous communication for every interaction would create unnecessary coupling between modules.

Using asynchronous messaging for every interaction would introduce unnecessary complexity and eventual consistency where an immediate response may be required.

## Decision

The communication mechanism will be selected based on the requirements of each interaction.

### Synchronous Communication

Synchronous communication will be used when the caller requires an immediate response in order to continue processing.

For example:

> The Mortgages module needs to determine whether a customer exists before accepting a mortgage application.

The caller waits for the result before continuing.

Within the modular monolith this may initially be implemented through an explicit module contract rather than an HTTP request.

If a module is later extracted into a separate service, the same interaction could become an HTTP/REST API call.

### Asynchronous Communication

Events will be used when something has happened and other modules should be able to react independently.

For example:

> `MortgageApplicationSubmitted`

Once the Mortgages module has successfully created an application, it can publish this event.

Other modules may react independently:

- Documents may generate required documents.
- Notifications may notify the customer or broker.
- Reporting may update reporting data.
- Other functionality could subscribe in the future without modifying the Mortgages module.

The Mortgages module does not need to wait for these operations before responding to the original request.

This reduces coupling between business capabilities.

## Events vs Commands

Events describe something that has already happened.

Examples:

- `MortgageApplicationSubmitted`
- `PaymentReceived`
- `CustomerVerified`

Commands request that something should happen.

Examples:

- `GenerateMortgageDocuments`
- `TakePayment`
- `VerifyCustomer`

This distinction will be maintained even if both types of message eventually use the same messaging infrastructure.

## Reliability Considerations

Asynchronous communication introduces additional concerns that must be handled deliberately.

These include:

- Messages being delivered more than once
- Consumers temporarily being unavailable
- Failed message processing
- Message ordering
- Eventual consistency
- Observability across asynchronous workflows

Consumers should therefore be designed to be **idempotent** where appropriate.

Retries should be used for transient failures rather than indiscriminately retrying all failures.

Failed messages should eventually be moved aside for investigation rather than retried indefinitely.

If an external message broker is introduced, dead-letter queues may be used for messages that cannot be successfully processed.

## Initial Implementation

The initial application is a modular monolith.

Communication will therefore remain in-process where practical.

Module boundaries and message contracts will nevertheless be designed so that the communication mechanism can evolve.

For example:

```text
Initial architecture

Mortgages
    |
    | MortgageApplicationSubmitted
    v
In-process event dispatcher
    |
    +----> Documents
    |
    +----> Notifications
```

If requirements later justify distributing these components:

```text
Distributed architecture

Mortgage Service
    |
    | MortgageApplicationSubmitted
    v
Message Broker
    |
    +----> Document Service
    |
    +----> Notification Service
```

The business meaning of the event remains the same even though its transport mechanism changes.

## Consequences

### Positive

This approach:

- Keeps simple interactions simple
- Avoids unnecessary distributed-system complexity
- Reduces coupling where asynchronous processing is appropriate
- Allows additional consumers to be introduced without changing the producer
- Provides a path from the modular monolith toward distributed services

### Negative

Using multiple communication styles requires engineers to understand when each is appropriate.

Asynchronous workflows also introduce complexity around:

- Debugging
- Monitoring
- Reliability
- Eventual consistency
- Duplicate message handling

## Guiding Principle

**Use synchronous communication when an immediate response is required. Use asynchronous communication when other parts of the system can react independently to something that has happened.**

Choose the simplest communication mechanism that satisfies the business requirement.