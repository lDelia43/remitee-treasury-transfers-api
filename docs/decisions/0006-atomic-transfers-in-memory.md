# ADR 0006: One lock and staged changes make a transfer atomic

Status: Superseded by [ADR 0009](0009-store-accounts-in-postgresql.md)

Date: 2026-12-22

## Context

A transfer changes two accounts and adds a ledger transaction. Either the three happen, or none does.

ASP.NET Core handles requests in parallel, so there is a second risk: two transfers can read the same balance at the same time, and both conclude that there are enough funds.

## Decision

`IUnitOfWork` runs the whole operation, from the lookup of the `operationId` to the last write.

- **One at a time.** A single asynchronous lock lets one transfer in, and the others wait.
- **Nothing is visible until the end.** The repositories hand out copies of the accounts. The changes are kept apart and applied together when the operation succeeds. If it fails or is rejected, they are dropped.

This changes three aggregates in one unit, while the usual DDD advice is to change one. It is deliberate: the challenge asks for a single atomic unit, and updating them separately would leave moments with the money debited and not yet credited.

## Alternatives considered

- **A lock per account.** Transfers between unrelated accounts could run in parallel. Discarded because both locks must always be taken in the same order, or two crossed transfers block each other forever, and nothing here needs that parallelism.
- **Optimistic concurrency.** Each account has a version, and the operation starts again if it changed. It fits a database well. Discarded here because it adds retries that a lock avoids.
- **`ConcurrentDictionary` alone.** Discarded because it protects each write, not the three together.
- **Debit, credit and undo the debit if something fails.** Discarded because other requests could see the intermediate balance, and the undo can fail too.

## Consequences

### Positive

- Within one instance, a balance cannot be spent twice and an operation cannot be left halfway.
- The handler reads as a list of steps, without locks.

### Costs

- Only one transfer runs at a time.
- The lock protects a single instance. With several, the guarantee would come from a database transaction that locks both accounts. That replaces the unit of work and the repositories, not the handler.
