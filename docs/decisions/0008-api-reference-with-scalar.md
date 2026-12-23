# ADR 0008: Serve the API reference with Scalar

Status: Accepted

Date: 2026-12-22

## Context

Whoever reviews the API needs to read its contract and try it without writing a client.

## Decision

- `Microsoft.AspNetCore.OpenApi` generates the OpenAPI document from the code, at `/openapi/v1.json`.
- Scalar shows it at `/scalar`, and sends requests from the browser.
- Both are served only in the Development environment, which is what [Microsoft recommends](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents) to limit the information that is disclosed.
- The toolbar, the AI chat and the usage tracking of Scalar are off, so the reference only talks to this API.

## Alternatives considered

- **Swagger UI, with Swashbuckle.** The best known option. Discarded because Scalar covers the same need on top of the document that Microsoft's package already generates.
- **Only `curl` examples.** No dependencies. The README includes them, but they do not show the whole contract.

## Consequences

### Positive

- The reference comes from the code, so it changes together with the endpoint.

### Costs

- Two more packages, used only during development.
