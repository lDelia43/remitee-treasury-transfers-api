# Domain

## Language

| Term | Meaning |
|---|---|
| Account | An internal treasury account. It holds a balance in one currency, and is active or frozen |
| Currency | `USD`, `ARS` or `CLP`, with the number of decimals it allows |
| Money | An amount together with its currency |
| Transfer | The operation: debit one account, credit another and record it |
| Ledger transaction | The immutable record of a completed transfer |
| Operation id | The key a client chooses for a transfer, so that repeating it is safe |
| fx | The price of one unit of the source currency, in the target currency |

## Model

- **`Account`** is an aggregate root. Its balance only changes through `Debit` and `Credit`.
- **`LedgerTransaction`** is an aggregate root. It only exists for completed transfers, so `COMPLETED` is its only status. A rejected transfer leaves no record in the ledger.
- **`TransferService`** is a domain service. It applies the rules that need both accounts, moves the funds and returns the `LedgerTransaction`.
- **`Money`** and **`Currency`** are value objects. They never change, and two of them are equal when their content is equal.

## Rules

| Rule | Enforced by |
|---|---|
| An amount never has more decimals than its currency allows | `Money` |
| An amount is never negative | `Money` |
| Amounts in different currencies are never added, subtracted or compared | `Money` |
| A conversion is `amount * fx`, left in the decimals of the target currency | `Money` |
| Only an active account is debited or credited | `Account` |
| An account only moves amounts in its own currency | `Account` |
| A balance never goes below zero | `Account` |
| A transfer is between two different accounts, and both are active | `TransferService` |
| An `fx` is required between different currencies, and rejected otherwise | `TransferService` |
| A transfer always credits something | `TransferService` |
| A recorded transfer never changes | `LedgerTransaction` |

## Conversion examples

They follow [ADR 0003](decisions/0003-truncate-the-credited-amount.md).

| Transfer | `fx` | Exact result | Credited |
|---|---|---|---|
| 100.00 USD to ARS | 1000 | 100000 | 100000.00 ARS |
| 10.55 USD to CLP | 950.5 | 10027.775 | 10027 CLP |
| 999.99 ARS to USD | 0.001 | 0.99999 | 0.99 USD |
| 0.01 USD to CLP | 50 | 0.5 | Rejected: it would credit nothing |
