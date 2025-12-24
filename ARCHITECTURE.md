# Technical Architecture

## Clean Architecture Layers
The project follows a standard four-layer separation:

* **Domain**: Core logic, entities, and abstractions. Zero external dependencies. Defacto source of truth for interfaces.
* **Application**: Commands and Queries (MediatR). Orchestrates business logic without direct Infrastructure knowledge.
* **Infrastructure**: EF Core, Stripe implementations, and external providers.
* **Api**: Thin controllers that map HTTP requests to MediatR commands.

## Implementation Details

### Result Pattern
Replaces exception-based flow for business failures (e.g., entity not found). Methods return `Result<T>` which explicitly contains an `Error` object on failure.

### Idempotency & Events
Stripe webhooks are not guaranteed to be delivered exactly once. We store every `ProcessedAt` timestamp for each `StripeEventId` in the database. Duplicate events are discarded early in the handler.

### External Services
Stripe integration is abstracted behind `IStripeService`. Both the interface and its implementation reside in the Domain (or Application/Infrastructure depending on preference, here moved to Domain as per project requirements) to keep the core logic self-contained.

### State Sync
The local `Subscription` table tracks Stripe's state. We primarily listen for:
1. `checkout.session.completed` for initial setup.
2. `customer.subscription.updated` for plan changes or status updates.
3. `customer.subscription.deleted` for cancellations.

### Error Handling
A global middleware catches unhandled exceptions and maps Domain-specific errors to standard HTTP status codes (400, 404, etc.).
