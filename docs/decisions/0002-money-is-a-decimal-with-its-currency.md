# ADR 0002: Money is a decimal amount with its currency

Status: Accepted

Date: 2026-12-22

## Context

The challenge asks to respect the decimals of each currency and to avoid floating-point errors.

Those errors are not theoretical here. `double` is binary and cannot represent most decimal fractions, so `1.15 * 100` gives 114.99999999999999. Truncated to CLP, which has no decimals, that loses a whole peso.

## Decision

- Amounts and `fx` are `decimal` from the JSON to the balance. They never go through `double`.
- An amount always travels with its currency, as a `Money`.
- `Money` rejects an amount with more decimals than its currency allows. 10.555 USD is a mistake in the request, and adjusting it silently would move an amount nobody asked for.
- Only a conversion adjusts decimals, following [ADR 0003](0003-truncate-the-credited-amount.md).

## Alternatives considered

- **`double`.** Discarded for the errors above.
- **Whole minor units, such as cents, in a `long`.** Exact, and common in payment systems. Discarded because `fx` has decimals anyway and the contract uses amounts like 100.00, so every entry and exit would need its own conversion.
- **A plain `decimal`, with the currency in another field.** Less code. Discarded because nothing would stop the code from adding USD to ARS.

## Consequences

### Positive

- Mixing currencies is an error instead of a wrong balance.
- The decimals of each currency are defined in one place.

### Costs

- Every amount has to be created through `Money`, even in tests.
