# ADR 0004: Reject `fx` between accounts of the same currency

Status: Accepted

Date: 2026-12-22

## Context

There is no conversion between accounts of the same currency. The challenge leaves open whether an `fx` that arrives anyway is ignored or rejected.

## Decision

It is rejected with `FX_NOT_ALLOWED`, even when it is 1. An `fx` of `null` counts as absent.

A client that sends `fx` expects a conversion. If there is none, it may have chosen the wrong account, and moving the money anyway would hide the mistake.

## Alternatives considered

- **Ignore it.** More tolerant, because a client could always send `fx`. Discarded because the mistake would end in a completed transfer, which is harder to undo than a rejection.
- **Accept it only when it is 1.** Discarded because it adds a special case and solves nothing.

## Consequences

### Positive

- A completed transfer did what the request described.

### Costs

- The client has to know whether the currencies differ before it sends `fx`.
