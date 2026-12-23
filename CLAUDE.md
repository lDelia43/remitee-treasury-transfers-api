# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Treasury Transfers API: a take-home challenge for Remitee. One endpoint, `POST /transfers`, moves funds between internal accounts, atomically and idempotently, with currency conversion.

## Commands

Docker has to be running, also for the tests: they start their own PostgreSQL with Testcontainers.

```bash
dotnet build
dotnet test

# One test class, or one test
dotnet test --filter "FullyQualifiedName~MoneyTests"
dotnet test --filter "FullyQualifiedName~Handle_Should_RecordWhatWasMoved"

# Once, before the first Docker Compose
cp compose/.env.example compose/.env

# API and database, on http://localhost:8080
docker compose -f compose/docker-compose.yml up --build

# Only the database, and the API with the SDK, on http://localhost:5001
docker compose -f compose/docker-compose.yml up --detach --wait db
dotnet run --project src/Treasury.Api

# New EF Core migration
dotnet ef migrations add <Name> --project src/Treasury.Infrastructure --startup-project src/Treasury.Api --output-dir Persistence/Migrations
```

- `/scalar` is the API reference, only in `Development`. `/health` does not check the database.
- The API applies the migrations when it starts, and creates the seed accounts if there are none. `down --volumes` goes back to the initial balances.
- A running `dotnet run` locks `src/Treasury.Api/bin` on Windows. To build or test meanwhile, add `--artifacts-path <another folder>`.

## Architecture

Clean Architecture with DDD, and CQRS through MediatR. `Api → Infrastructure → Application → Domain`; `Contracts` has only the DTOs of the API.

A request goes through these steps:

1. `TransferController` builds the command and sends it. It has no logic.
2. `ValidateBehavior` runs the FluentValidation validator before the handler: what can be known from the request alone.
3. `CreateTransferCommandHandler` runs everything else inside `IUnitOfWork.Execute`, which commits only if the result is not an error.
4. The controller throws a `DomainException` with the errors, and `GlobalExceptionHandler` writes `{ code, message }`.

What is easy to break:

- **The order in the handler.** `GetForTransfer` locks both accounts with `FOR UPDATE`, always by id so that crossed transfers cannot deadlock. Only then is the `operationId` looked up, so that simultaneous copies wait and find the first transaction. The unique index on `OperationId` is the last barrier.
- **The order of the checks** is part of the contract in `docs/API.md`, and tests cover it.
- **A rejected transfer records nothing**, so its `operationId` can be used again.
- **`createdAt` is cut to milliseconds.** PostgreSQL keeps fewer digits than .NET, and a retry has to return the same date.
- **Amounts are always `Money`**: a `decimal` with its currency, never negative nor with more decimals than the currency allows. A conversion truncates. EF Core maps it as a `ComplexProperty`, in two columns.

Errors are `ErrorOr` values, not exceptions, and they are all in `DomainErrors`. The type of the error decides the status: `Validation` 400, `NotFound` 404, `Conflict` 409, `Failure` 422.

## Tests

One project, with folders that mirror `src/`. Domain tests use plain objects, handler tests use Moq, and the storage and endpoint tests share one PostgreSQL container through `[Collection(PostgresServer.COLLECTION)]`, with a new database for each one.

## Conventions

- Constants and `static readonly` fields that act as constants are `UPPER_SNAKE_CASE`.
- Tests are named `Method_Should_Result_WhenCondition`.
- Almost no comments: one line, only where the code would look wrong without it.
- Code, documents, issues and pull requests are in English.
- `appsettings.json` and `appsettings.Development.json` have the same keys.
- A change in behaviour updates its document in `docs/` in the same pull request. Decisions are in `docs/decisions/`.

## Workflow

Issue, branch from `main` (`type/issue-description`), Conventional Commits and a pull request that says `Closes #N`, merged with a merge commit. See `docs/WORKFLOW.md`.

Each merge to `main` is deployed to Railway when the GitHub checks pass. The path of the `Dockerfile` is a setting of the service there, not in this repository: if it moves, change it in Railway before merging.
