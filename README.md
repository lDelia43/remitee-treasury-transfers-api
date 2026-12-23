<p align="center">
  <img width="500" height="300" alt="Remitee" src="docs/images/remitee-banner.png" />
</p>
<p align="center">
  <img alt="API reference of POST /transfers, served with Scalar" src="docs/images/scalar.png" />
</p>

# Treasury Transfers API

Backend for the **Treasury Transfers** technical challenge (Remitee): a REST API that moves funds between internal treasury accounts, atomically and idempotently.

Built with **.NET 10**, following **Clean Architecture**, **DDD** and **CQRS**.

> **Status:** the structure of the project is ready and the business rules are next. Until [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) is done, `POST /transfers` answers 500.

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

One of these two:

- [Docker](https://www.docker.com/), with Docker Compose
- [.NET SDK 10.0](https://dotnet.microsoft.com/download)

## Running the API

There is no database and nothing to configure. Balances live in memory, so a restart brings back the seed accounts.

### Option A: Docker Compose (recommended)

```bash
docker compose up --build
```

- API: `http://localhost:8080`
- API reference: `http://localhost:8080/scalar`

`docker compose down` stops it. Set `API_PORT` to use a port other than 8080.

### Option B: .NET SDK

```bash
dotnet run --project src/Treasury.Api
```

- API: `http://localhost:5001`
- API reference: `http://localhost:5001/scalar`

## Tests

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
- **Scalar**: the API reference is generated from the code and can send requests. [ADR 0008](docs/decisions/0008-api-reference-with-scalar.md)

The rest, with the alternatives that were discarded, are in [`docs/decisions/`](docs/README.md#decision-records).

## Documentation

What the service does, how it is built and why is in [`docs/`](docs/README.md).
