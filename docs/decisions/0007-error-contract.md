# ADR 0007: Errors carry a stable code, and the domain returns them

Status: Accepted

Date: 2026-12-22

## Context

The challenge asks for an appropriate HTTP status and a `{ code, message }` body. ASP.NET Core answers with another shape by default, `ProblemDetails`.

## Decision

Every error uses `{ code, message }`, including malformed JSON and unexpected failures. The full list is in [`API.md`](../API.md). The status tells the kind of problem:

| Status | Meaning |
|---|---|
| 400 | The request is wrong by itself, whatever the state of the accounts |
| 404 | An account does not exist |
| 409 | The `operationId` was already used for another transfer |
| 422 | The request is well formed, but a rule rejects it for these accounts |
| 500 | Unexpected failure. The details go to the log and not to the client |

- Each response carries one error: the first one found.
- What ASP.NET Core rejects on its own, such as an unknown address, has the same body, and the name of the status as its `code`.
- `Account` and `Money` return their errors as `ErrorOr` values instead of throwing. Running out of funds is an expected answer, not a failure of the program, and this way each rule brings its own code.

## Alternatives considered

- **`ProblemDetails`.** It is the standard of the framework. Discarded because the challenge defines another body.
- **`400` for every rejection.** Simpler. Discarded because the client could not tell a wrong request from one that could work later, for example with more funds.
- **Throw exceptions from the domain and catch them in the handler.** It keeps the domain free of libraries. Discarded because the exception would also have to carry the code, and a forgotten `catch` would turn a rejection into a 500.

## Consequences

### Positive

- A client can react to `code` without reading the message.
- The signature of `Debit` shows that it can be rejected.

### Costs

- The domain depends on one library, `ErrorOr`.
- A request with several problems discovers them one at a time.
