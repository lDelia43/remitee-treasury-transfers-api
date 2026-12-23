# ADR 0003: Truncate the credited amount

Status: Accepted

Date: 2026-12-22

## Context

`amount * fx` can have more decimals than the target currency allows. 10.55 USD at an `fx` of 950.5 is 10027.775 CLP, and CLP has no decimals. The challenge asks to round or truncate, and to explain the choice.

## Decision

- The credited amount is truncated to the decimals of the target currency: 10027 CLP.
- A transfer whose credit would be truncated to zero is rejected with `CREDIT_TOO_SMALL`. Otherwise the source would pay and the target would receive nothing.

Truncating never credits more than the exact result, so a conversion never creates money. The difference is always smaller than the smallest unit of the target currency, and it is not hidden: the ledger transaction keeps the amount debited, the `fx` and the amount credited, so it can be calculated again.

## Alternatives considered

| Policy | 10027.775 CLP | 0.99999 USD | Trade-off |
|---|---|---|---|
| **Truncate** | 10027 | 0.99 | Never credits more than the exact result, and always errs in the same direction |
| Round half up | 10028 | 1.00 | Closer to the exact result, but sometimes credits more than it |
| Round half to even | 10028 | 1.00 | Like half up, without its bias when the result is exactly in the middle |

## Consequences

### Positive

- The result is easy to predict and to check by hand.
- No conversion credits money that the rate did not produce.

### Costs

- The target receives up to one unit less than with rounding, and over many transfers that adds up.
- A production ledger would record the difference in an account of its own. Here it can only be calculated.
