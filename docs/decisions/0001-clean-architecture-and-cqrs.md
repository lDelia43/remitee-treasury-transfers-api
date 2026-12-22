# ADR 0001: Clean Architecture, with CQRS through MediatR

Status: Accepted

Date: 2026-12-22

## Context

The service has one endpoint, but the rules behind it move money. They have to be easy to find, to test and to trust, whatever the transport or the storage.

## Decision

- Five projects with dependencies that point to the domain, as described in [`ARCHITECTURE.md`](../ARCHITECTURE.md).
- The domain follows DDD: aggregates that protect their own rules, and value objects for money.
- CQRS through MediatR: a write is a command, a read is a query, and each one has its own handler. Today there is one command and no query, because the challenge asks for no read endpoint.
- The validation of the request is a MediatR step that runs before the handler, so no use case can forget it.

## Alternatives considered

- **One project, with a minimal API and a service class.** Less code, and enough for one endpoint. Discarded because the rules, HTTP and the storage would share the same place, and each new operation would make them harder to separate.
- **The same layers without MediatR.** The controller would call the handler directly, with one dependency less. Discarded because each use case would have to remember to call its validation, and so would any later step such as metrics.

## Consequences

### Positive

- The rules are tested without HTTP or storage.
- Moving from memory to a database changes `Treasury.Infrastructure` and leaves the rules alone.

### Costs

- More projects and files than one endpoint needs.
- MediatR and AutoMapper require a commercial license in production. Without a key they log a warning that allows development and testing.
