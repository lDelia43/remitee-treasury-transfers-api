<p align="center">
  <img width="500" height="300" alt="Remitee" src="docs/images/remitee-banner.png" />
</p>
<p align="center">
  <img alt="API reference of POST /transfers, served with Scalar" src="docs/images/scalar.png" />
</p>
<p align="center">
  <img alt="A transfer from USD to ARS sent from Scalar, with its response" src="docs/images/scalar-transfer.png" />
</p>

# Treasury Transfers API

Backend for the **Treasury Transfers** technical challenge (Remitee): a REST API that moves funds between internal treasury accounts, atomically and idempotently.

Built with **.NET 10**, following **Clean Architecture**, **DDD** and **CQRS**.

**Try it online:** [api-production-5391a7df.up.railway.app/scalar](https://api-production-5391a7df.up.railway.app/scalar). The accounts are fictional and everyone who tries it shares them, so the balances may have changed. To send the example again, use a new `operationId`.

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

First, create the file with the local settings:

```bash
cp compose/.env.example compose/.env
```

Its values work as they are. The first time, the API creates its tables and the seed accounts in PostgreSQL, which runs in Docker.

### Option A: Docker Compose (recommended)

```bash
docker compose -f compose/docker-compose.yml up --build
```

- API: `http://localhost:8080`
- API reference: `http://localhost:8080/scalar`
- Health: `http://localhost:8080/health`

`docker compose -f compose/docker-compose.yml down` stops it and keeps the balances. Add `--volumes` to erase them and go back to the seed accounts.

If port 8080 is taken, change `API_PORT` in `compose/.env`. If 5433, the one of the database, is taken, change `DB_PORT`.

### Option B: .NET SDK

```bash
# Only the database
docker compose -f compose/docker-compose.yml up --detach --wait db

dotnet run --project src/Treasury.Api
```

With another password or `DB_PORT`, change the connection string in `src/Treasury.Api/appsettings.Development.json` too.

- API: `http://localhost:5001`
- API reference: `http://localhost:5001/scalar`

## Trying it

These are the seed accounts:

| Account | Currency | Balance | Status |
|---|---|---|---|
| `ACC-USD-1` | USD | 10000.00 | Active |
| `ACC-USD-2` | USD | 500.00 | Active |
| `ACC-ARS-1` | ARS | 1000000.00 | Active |
| `ACC-CLP-1` | CLP | 0 | Active |
| `ACC-FROZEN` | USD | 9999.00 | Frozen |

The commands are for a Bash terminal, such as Git Bash on Windows, with the API in Docker Compose. The `id` and `createdAt` will be different.

### A transfer in the same currency

```bash
curl -X POST http://localhost:8080/transfers -H "Content-Type: application/json" -d '{
  "operationId": "5d0c7b1e-3f7a-4a53-9c43-0b1f6b0f2a11",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-USD-2",
  "amount": 100.00,
  "currency": "USD"
}'
```

`201 Created`

```json
{
  "id": "tx-6a7a8f00-8c9c-44f4-9e20-b3051d7fc6c0",
  "operationId": "5d0c7b1e-3f7a-4a53-9c43-0b1f6b0f2a11",
  "status": "COMPLETED",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-USD-2",
  "amountDebited": 100.00,
  "amountCredited": 100.00,
  "createdAt": "2026-12-23T02:41:55.649Z"
}
```

### A conversion

10.55 USD at 950.5 are 10027.775 CLP. CLP has no decimals, so 10027 are credited.

```bash
curl -X POST http://localhost:8080/transfers -H "Content-Type: application/json" -d '{
  "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-CLP-1",
  "amount": 10.55,
  "currency": "USD",
  "fx": 950.5
}'
```

`201 Created`

```json
{
  "id": "tx-5b406056-78cf-41ff-b42e-be2c4f831495",
  "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
  "status": "COMPLETED",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-CLP-1",
  "amountDebited": 10.55,
  "amountCredited": 10027,
  "createdAt": "2026-12-23T02:41:55.86Z"
}
```

### The same `operationId` again

Send the conversion again: the response is the same, with the same `id` and `createdAt`, and nothing moves. With different data it is a `409`.

### A rejection

```bash
curl -X POST http://localhost:8080/transfers -H "Content-Type: application/json" -d '{
  "operationId": "c81d4e2e-bcf2-4e2b-8a43-1f0b2c6d7e88",
  "sourceAccountId": "ACC-USD-2",
  "targetAccountId": "ACC-USD-1",
  "amount": 9999.00,
  "currency": "USD"
}'
```

`422 Unprocessable Entity`

```json
{
  "code": "INSUFFICIENT_FUNDS",
  "message": "The source account does not have enough funds."
}
```

Every error is in [`docs/API.md`](docs/API.md#errors).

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
- **The credited amount is truncated** to the decimals of the target currency, so a conversion never creates money. [ADR 0003](docs/decisions/0003-truncate-the-credited-amount.md)
- **`fx` between accounts of the same currency is rejected**, not ignored, because it shows a mistake of the client. [ADR 0004](docs/decisions/0004-reject-fx-for-the-same-currency.md)
- **PostgreSQL**: balances, transactions and keys survive a restart, and a transfer locks its two accounts so that nobody spends the same balance twice. The challenge asks for less, only memory. [ADR 0009](docs/decisions/0009-store-accounts-in-postgresql.md)
- **Idempotency by `operationId`**: a repeated request returns the original transaction and moves nothing, even when the copies arrive at the same time. [ADR 0005](docs/decisions/0005-idempotency-by-operation-id.md)
- **Scalar**: the API reference is generated from the code and can send requests. [ADR 0008](docs/decisions/0008-api-reference-with-scalar.md)

The rest, with the alternatives that were discarded, are in [`docs/decisions/`](docs/README.md#decision-records).

## Before using this in production

- **Authentication**, and a limit on how many requests a client can send.
- **The `fx` from a trusted source.** Now the client chooses it.
- **The password of the database** outside the repository, and the migrations as a step of the deployment instead of when the API starts.
- **A `409` for one more case.** Two simultaneous requests with the same `operationId` and no account in common move the money once, but the second one gets a `500`.

## Use of AI

The code, the tests and the documents were written with Claude Code. I chose the stack and the architecture, and reviewed the changes in pull requests.

## Documentation

What the service does, how it is built and why is in [`docs/`](docs/README.md). It is written by hand because the project is small. [In a larger one](docs/README.md#in-a-larger-project), most of it would come from the code, the issues and the pull requests.
