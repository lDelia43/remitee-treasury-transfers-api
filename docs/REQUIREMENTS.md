# Requirements

What the challenge asks for, where it is defined and which issue delivers it.

| # | Requirement | Defined in | Issue |
|---|---|---|---|
| R1 | `POST /transfers` moves funds from one internal account to another | [API](API.md) | [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R2 | The debit, the credit and the ledger record are one atomic unit | [ADR 0009](decisions/0009-store-accounts-in-postgresql.md) | [#7](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/7), [#22](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/22) |
| R3 | Every error has an appropriate HTTP status and a `{ code, message }` body | [ADR 0007](decisions/0007-error-contract.md) | [#8](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/8) |
| R4 | The amount is valid | [API](API.md) | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5), [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R5 | Both accounts exist, and they are different | [API](API.md) | [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R6 | Both accounts are active | [Domain](DOMAIN.md) | [#6](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/6) |
| R7 | The source account covers the amount, and no balance goes below zero | [Domain](DOMAIN.md) | [#6](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/6) |
| R8 | `currency` is the currency of the source account | [Domain](DOMAIN.md) | [#6](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/6), [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R9 | Between accounts of the same currency, `fx` is ignored or rejected, and the choice is documented | [ADR 0004](decisions/0004-reject-fx-for-the-same-currency.md) | [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R10 | Between different currencies, `fx` is required and the credit is `amount * fx` | [Domain](DOMAIN.md) | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5), [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) |
| R11 | Balances keep the decimals of their currency: USD 2, ARS 2 and CLP 0 | [ADR 0002](decisions/0002-money-is-a-decimal-with-its-currency.md) | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5) |
| R12 | The credited amount is rounded or truncated to the decimals of the target currency, and the policy is documented | [ADR 0003](decisions/0003-truncate-the-credited-amount.md) | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5) |
| R13 | Amounts have no floating-point errors | [ADR 0002](decisions/0002-money-is-a-decimal-with-its-currency.md) | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5) |
| R14 | An `operationId` that was already completed is not executed again | [ADR 0005](decisions/0005-idempotency-by-operation-id.md) | [#10](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/10) |
| R15 | The seed accounts are loaded in memory at startup | [Seed](#seed) | [#7](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/7), [#22](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/22) |
| R16 | Tests cover the transfer, the conversion, each rejection, the repeated operation and the decimals | Each issue | [#5](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/5) to [#10](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/10) |
| R17 | The README explains how to install, run and test, with `curl` examples | | [#11](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/11) |

## Seed

| Account | Currency | Balance | Status |
|---|---|---|---|
| `ACC-USD-1` | USD | 10000.00 | Active |
| `ACC-USD-2` | USD | 500.00 | Active |
| `ACC-ARS-1` | ARS | 1000000.00 | Active |
| `ACC-CLP-1` | CLP | 0 | Active |
| `ACC-FROZEN` | USD | 9999.00 | Frozen |

They are created in PostgreSQL and not in memory. [ADR 0009](decisions/0009-store-accounts-in-postgresql.md) explains why.

## Beyond the challenge

These are not asked for. They make the project easier to run and to review.

| Addition | Issue |
|---|---|
| Docker Compose, to run the API without installing .NET | [#12](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/12) |
| API reference with Scalar | [#3](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/3) |
| Build and tests on every pull request | [#4](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/4) |
| PostgreSQL, so that balances and transactions survive a restart | [#22](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/22) |
| A public URL to try the API, on Railway | [#23](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/23) |

## Out of scope

The challenge asks for neither endpoints to create or read accounts nor authentication.
