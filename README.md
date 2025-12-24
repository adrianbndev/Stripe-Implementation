# Stripe Billing Module (.NET 8)

A production-ready billing system for multi-tenant SaaS. Implements Subscriptions, Webhooks, and Customer Portal using Clean Architecture and MediatR.

## Core Features
* **Stripe Checkout**: End-to-end flow for new subscriptions.
* **Webhook Sync**: Reliable background updates for subscription state (handles `active`, `past_due`, `canceled`).
* **Customer Portal**: Direct Stripe-hosted management for users.
* **Idempotency**: Built-in protection against duplicate webhook events.
* **Feature Gating**: Query-based access control for premium functionalities.

## Architecture
Built with **Clean Architecture** and **SOLID** principles. Check [ARCHITECTURE.md](./ARCHITECTURE.md) for the technical deep-dive.

```mermaid
graph LR
    API[Billing.Api] --> App[Billing.Application]
    App --> Domain[Billing.Domain]
    Infra[Billing.Infrastructure] --> Domain
    Infra --> App
```

## Setup

### 1. Environment Variables
Create a `.env` in the root (see `.env.example`):

```env
DB_CONNECTION_STRING=Host=localhost;Database=billing;Username=postgres;Password=...
STRIPE_SECRET_KEY=sk_test_...
STRIPE_WEBHOOK_SECRET=whsec_...
STRIPE_SUCCESS_URL=...
STRIPE_CANCEL_URL=...
STRIPE_PRICE_ID_BASIC=...
STRIPE_PRICE_ID_PREMIUM=...
```

### 2. Infrastructure
Spin up the database:
```bash
docker-compose up -d
```
Migrations are applied automatically when the API starts.

### 3. Run
```bash
dotnet run --project Billing.Api
```

## Testing
Run unit tests for state transitions and query handlers:
```bash
dotnet test
```

## API Endpoints
* `POST /api/billing/checkout`: Starts a checkout session.
* `POST /api/billing/portal`: Returns a portal login URL.
* `GET /api/billing/{tenantId}/status`: Current subscription data.
* `POST /api/billing/webhook`: Stripe-originated event receiver.
