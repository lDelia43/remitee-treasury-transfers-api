# ADR 0005: `operationId` makes a retry safe

Status: Accepted

Date: 2026-12-22

## Context

A client that receives no response does not know whether its transfer was made. It has to be able to send it again without moving the money twice.

The same protection has to hold against a client that sends the same request over and over, by mistake or on purpose, one after another or all at once.

## Decision

**One `operationId`, at most one ledger transaction**, however many times it arrives.

- **Same `operationId` and same data:** nothing moves, and the response is the original one, with the same `id`, `createdAt` and `201` status. The client handles a retry exactly like a first attempt.
- **Same `operationId` and different data:** it is rejected with `409` and `OPERATION_ID_REUSED`. Returning the original transaction would make the client believe that the new transfer was made.
- **A rejected transfer does not use up its `operationId`.** Nothing was recorded, so it can be sent again once the problem is solved.
- The `operationId` is stored in the ledger transaction and looked up there. There is no separate list of keys that could disagree with the ledger.
- The lookup and the movement happen inside the same unit of work ([ADR 0009](0009-store-accounts-in-postgresql.md)). If they were separate, two simultaneous requests could both find nothing, and both would move the money. The accounts are locked before the lookup, so the copies of a request wait for the first one and then find its transaction.

## Alternatives considered

- **Answer `200` to a repeated request.** It shows that nothing was created. Discarded because the client would have to treat two statuses as the same success.
- **Answer `409` to every repeated request.** Simple. Discarded because a client that lost the response would never recover its transaction.
- **Return the original transaction without comparing the data.** Less code. Discarded because it hides a client that reuses keys by mistake.

## Consequences

### Positive

- Retrying is always safe, also when the retries arrive at the same time.
- Spamming a request gains nothing: every copy gets the same transaction back.
- The keys survive a restart, and a unique index makes the database enforce the same rule.

### Costs

- The response does not say whether it was a first attempt or a repetition.
- Repeated requests are answered, not blocked. Limiting how many requests a client can send is a different protection, and it is not part of this service.
