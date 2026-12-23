# ADR 0009: PostgreSQL stores the accounts and the ledger

Status: Accepted

Date: 2026-12-22

## Context

The challenge asks for the seed accounts to be loaded in memory, and it was built like that first: one lock and staged changes ([ADR 0006](0006-atomic-transfers-in-memory.md)). It has two limits:

- A restart loses the balances, the transactions and every `operationId`.
- The lock only protects one instance of the API.

## Decision

PostgreSQL stores the accounts and the ledger, through Entity Framework Core.

- **One transaction.** `IUnitOfWork` runs the operation in a database transaction. It is committed if the operation succeeds, and rolled back if it fails or is rejected.
- **Both accounts are locked when they are read**, with `SELECT ... FOR UPDATE`. Another transfer that needs one of them waits, and then reads the new balance.
- **The locks are always taken in the order of the account ids.** Otherwise a transfer from A to B and another from B to A could wait for each other.
- **`operationId` has a unique index.** The database never accepts a second transaction with the same one.
- **The API prepares the database when it starts.** It applies the migrations, and creates the seed accounts if there are none.

## Alternatives considered

- **Keep the accounts in memory.** It is what the challenge asks for, and it needs nothing else to run. Discarded because of the two limits above.
- **Keep both, and choose one by configuration.** Discarded because every guarantee would have to be written, tested and explained twice.
- **A single lock in the database for every transfer.** Simpler, because the order stops mattering. Discarded because transfers between unrelated accounts would wait for each other.
- **Optimistic concurrency.** Each account has a version, and the operation starts again if it changed. Discarded because a treasury has few accounts and many transfers over them, so it would start again often.

## Consequences

### Positive

- Balances, transactions and keys survive a restart.
- Several instances of the API can work at the same time.
- Transfers between unrelated accounts run in parallel.
- The rules of the domain did not change. `Account` and `LedgerTransaction` only gained the empty constructor that Entity Framework Core needs.

### Costs

- The API needs a database to run. Docker Compose starts it.
- The tests that use the database need Docker.
- Applying the migrations at startup is simple with one instance. With several, it should be a separate step of the deployment.
