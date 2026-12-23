<p align="center">
  <img width="500" height="300" alt="Remitee" src="docs/images/remitee-banner.png" />
</p>
<p align="center">
  <img alt="API reference of POST /transfers, served with Scalar" src="docs/images/scalar.png" />
</p>

# Treasury Transfers API

Backend for the **Treasury Transfers** technical challenge (Remitee): a REST API that moves funds between internal treasury accounts, atomically and idempotently.

Built with **.NET 10**, following **Clean Architecture**, **DDD** and **CQRS**.

## Architecture

The solution is organized in layers, with dependencies always pointing toward the domain:

```
Treasury.Api            ──►  Application, Infrastructure, Contracts (HTTP and startup)
Treasury.Infrastructure ──►  Application                            (storage)
Treasury.Application    ──►  Domain                                 (use cases)
Treasury.Contracts      ──►  (no other project)                     (request and responses)
Treasury.Domain         ──►  (no other project)                     (business rules)
```

[`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) follows a request through them.

## Requirements

- [Docker](https://www.docker.com/), with Docker Compose. It is enough to run the API.
- [.NET SDK 10.0](https://dotnet.microsoft.com/download), only to run it outside Docker or to run the tests.

## Running the API

There is nothing to configure. The first time, the API creates its tables and the seed accounts in PostgreSQL, which runs in Docker.

### Option A: Docker Compose (recommended)

```bash
docker compose up --build
```

- API: `http://localhost:8080`
- API reference: `http://localhost:8080/scalar`

`docker compose down` stops it and keeps the balances. Add `--volumes` to erase them and go back to the seed accounts.

Set `API_PORT` if port 8080 is taken, and `DB_PORT` if 5433, the one of the database, is.

### Option B: .NET SDK

```bash
# Only the database
docker compose up --detach --wait db

dotnet run --project src/Treasury.Api
```

With another `DB_PORT`, the API also needs its connection string in `ConnectionStrings__Default`.

- API: `http://localhost:5001`
- API reference: `http://localhost:5001/scalar`

## Tests

Docker has to be running: the tests that need a database start their own PostgreSQL.

```bash
# Run all tests
dotnet test

# Run a single test class
dotnet test --filter "FullyQualifiedName~ApiReferenceTests"
```

GitHub Actions builds the solution, runs every test and starts the Docker Compose on each pull request.

## Technical decisions

- **Clean Architecture, DDD and CQRS**: the rules about money know nothing about HTTP or storage, so they can be tested on their own. [ADR 0001](docs/decisions/0001-clean-architecture-and-cqrs.md)
- **`decimal` and a `Money` type**: no floating-point errors, and no way to mix two currencies by mistake. [ADR 0002](docs/decisions/0002-money-is-a-decimal-with-its-currency.md)
- **PostgreSQL**: balances, transactions and keys survive a restart, and a transfer locks its two accounts so that nobody spends the same balance twice. The challenge asks for less, only memory. [ADR 0009](docs/decisions/0009-store-accounts-in-postgresql.md)
- **Idempotency by `operationId`**: a repeated request returns the original transaction and moves nothing, even when the copies arrive at the same time. [ADR 0005](docs/decisions/0005-idempotency-by-operation-id.md)
- **Scalar**: the API reference is generated from the code and can send requests. [ADR 0008](docs/decisions/0008-api-reference-with-scalar.md)

The rest, with the alternatives that were discarded, are in [`docs/decisions/`](docs/README.md#decision-records).

## Documentation

What the service does, how it is built and why is in [`docs/`](docs/README.md).
