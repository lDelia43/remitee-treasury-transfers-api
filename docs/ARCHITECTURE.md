# Architecture

Clean Architecture in five projects. Dependencies point to the domain, so the rules about money know nothing about HTTP or storage. [ADR 0001](decisions/0001-clean-architecture-and-cqrs.md) explains why.

```
Treasury.Api            ──►  Application, Infrastructure, Contracts
Treasury.Infrastructure ──►  Application
Treasury.Application    ──►  Domain
Treasury.Contracts      ──►  (no other project)
Treasury.Domain         ──►  (no other project)
```

| Project | Responsibility |
|---|---|
| `src/Treasury.Domain` | Accounts, money and ledger transactions, with their rules |
| `src/Treasury.Application` | The use case, its validation, and the interfaces it needs from storage |
| `src/Treasury.Infrastructure` | Storage in PostgreSQL: mapping, migrations, repositories, unit of work and seed accounts |
| `src/Treasury.Contracts` | The request and the responses of the API |
| `src/Treasury.Api` | Controller, error handling, API reference and startup |
| `tests/Treasury.Tests` | Every test, in folders that mirror `src/` |

## What happens during a request

1. `TransferController` turns the request into a `CreateTransferCommand` and sends it through MediatR. It decides nothing.
2. `ValidateBehavior` runs before the handler and checks what can be known from the request alone.
3. `CreateTransferCommandHandler` coordinates the operation inside one unit of work. It locks both accounts, looks up the `operationId`, checks the rules that need both accounts, moves the funds and records the transaction.
4. `Account` and `Money` protect every balance and every amount.
5. The unit of work commits every change at once, or rolls them all back.
6. The handler returns the transaction or the error, as an `ErrorOr`. `GlobalExceptionHandler` gives each error its status and its body.

## Where a rule goes

| What the rule needs | Where it goes | Example |
|---|---|---|
| Only the request | `CreateTransferCommandValidator` | The two accounts are different |
| Data that has to be loaded | `CreateTransferCommandHandler` | Both accounts exist and are active |
| To protect a balance or an amount | `Account` or `Money`, in `Treasury.Domain` | There are enough funds |
| HTTP | `Treasury.Api` | The status of each error |

## Running it

`compose/docker-compose.yml` starts the API and its PostgreSQL database. It reads the password and the connection string from `compose/.env`, which is not in the repository. When the API starts, it applies the migrations and creates the seed accounts if there are none.

The data is in a Docker volume, so a restart keeps it.

The public version runs on Railway, with the same `Dockerfile` and its own PostgreSQL. Each merge to `main` is deployed when its checks pass. Its settings are environment variables there:

| Variable | Value |
|---|---|
| `ConnectionStrings__Default` | The database of Railway |
| `ASPNETCORE_ENVIRONMENT` | `Development`, so that the API reference is served |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true`, so that the API reference sends its requests with `https` |
| `PORT` | `8080` |

## Tests

| Level | What it covers | How |
|---|---|---|
| Domain | Each rule and its limits | Plain objects, without mocks |
| Handler | The steps of a transfer and the order of its checks | Repositories replaced with Moq |
| Storage | The seed accounts, all or nothing, and simultaneous operations | The real services of `AddInfrastructure`, over a PostgreSQL in Docker |
| Endpoint | The whole path: JSON, validation, statuses, atomicity and simultaneous requests | The real API with `WebApplicationFactory`, over the same PostgreSQL |
