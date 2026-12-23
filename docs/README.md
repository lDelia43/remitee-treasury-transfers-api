# Documentation

What this service does, how it is built and why.

| Document | What it answers |
|---|---|
| [`REQUIREMENTS.md`](REQUIREMENTS.md) | What the challenge asks for, and which issue delivers each part |
| [`API.md`](API.md) | The contract of `POST /transfers`: request, response and errors |
| [`DOMAIN.md`](DOMAIN.md) | What an account, an amount and a ledger transaction are, and the rules they enforce |
| [`ARCHITECTURE.md`](ARCHITECTURE.md) | How the code is organised, and what happens during a request |
| [`WORKFLOW.md`](WORKFLOW.md) | How a change goes from an issue to `main` |

## Decision records

Each one explains a choice, what was discarded and what it costs.

| ADR | Decision | Status |
|---|---|---|
| [0001](decisions/0001-clean-architecture-and-cqrs.md) | Clean Architecture, with CQRS through MediatR | Accepted |
| [0002](decisions/0002-money-is-a-decimal-with-its-currency.md) | Money is a decimal amount with its currency | Accepted |
| [0003](decisions/0003-truncate-the-credited-amount.md) | Truncate the credited amount | Accepted |
| [0004](decisions/0004-reject-fx-for-the-same-currency.md) | Reject `fx` between accounts of the same currency | Accepted |
| [0005](decisions/0005-idempotency-by-operation-id.md) | `operationId` makes a retry safe | Accepted |
| [0006](decisions/0006-atomic-transfers-in-memory.md) | One lock and staged changes make a transfer atomic | Superseded by 0009 |
| [0007](decisions/0007-error-contract.md) | Errors carry a stable code, and the domain returns them | Accepted |
| [0008](decisions/0008-api-reference-with-scalar.md) | Serve the API reference with Scalar | Accepted |
| [0009](decisions/0009-store-accounts-in-postgresql.md) | PostgreSQL stores the accounts and the ledger | Accepted |

## In a larger project

These documents are written by hand because the project is small. In a larger one they would soon be out of date, so each fact would live in one place that is maintained anyway:

| Document | What would replace it |
|---|---|
| `API.md` | The API reference, which is generated from the code |
| `REQUIREMENTS.md` | The issues |
| `decisions/` | The pull request that makes each decision |

What the code cannot explain by itself, such as the architecture and the business rules, would stay.

## Rules for these documents

- They describe the agreed design. What is already built is tracked in the issues.
- A decision is `Proposed` until it is approved, and `Accepted` after that.
- A change in behaviour updates its document in the same pull request.
