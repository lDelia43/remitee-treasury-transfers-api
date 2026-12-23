# API

This contract is agreed before the code. [#9](https://github.com/lDelia43/remitee-treasury-transfers-api/issues/9) delivers it.

## `POST /transfers`

Moves funds from one internal account to another.

### Request

```json
{
  "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-ARS-1",
  "amount": 100.00,
  "currency": "USD",
  "fx": 1000
}
```

| Field | Required | Rule |
|---|---|---|
| `operationId` | Yes | UUID chosen by the client. It identifies the operation, so a retry is safe |
| `sourceAccountId` | Yes | The account to debit |
| `targetAccountId` | Yes | The account to credit. It cannot be the source |
| `amount` | Yes | In the source currency. Greater than zero, with no more decimals than that currency allows |
| `currency` | Yes | `USD`, `ARS` or `CLP`. It must be the currency of the source account |
| `fx` | Only between different currencies | Price of one unit of the source currency, in the target currency. Greater than zero |

### Response

`201 Created`

```json
{
  "id": "tx-7c0e2f64-1d3b-4a58-8e97-b5a0c6d4f213",
  "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
  "status": "COMPLETED",
  "sourceAccountId": "ACC-USD-1",
  "targetAccountId": "ACC-ARS-1",
  "amountDebited": 100.00,
  "amountCredited": 100000.00,
  "createdAt": "2026-05-28T13:00:00.000Z"
}
```

`amountDebited` is in the source currency, `amountCredited` in the target currency, and `createdAt` in UTC.

Sending the same request again returns this same response and moves nothing: see [ADR 0005](decisions/0005-idempotency-by-operation-id.md).

### Errors

Every error has the same body. `code` is stable and meant for programs. `message` is meant for people and may change.

```json
{
  "code": "INSUFFICIENT_FUNDS",
  "message": "The source account does not have enough funds."
}
```

| Status | `code` | When |
|---|---|---|
| 400 | `INVALID_REQUEST` | The body is not valid JSON, or a field is missing or has the wrong type |
| 400 | `SAME_ACCOUNT` | The source and the target are the same account |
| 400 | `UNSUPPORTED_CURRENCY` | `currency` is not USD, ARS or CLP |
| 400 | `INVALID_AMOUNT` | `amount` is zero, negative or has more decimals than its currency allows |
| 400 | `INVALID_FX` | `fx` is zero, negative or too large to convert `amount` |
| 404 | `ACCOUNT_NOT_FOUND` | One of the accounts does not exist |
| 409 | `OPERATION_ID_REUSED` | `operationId` already completed a transfer with different data |
| 422 | `ACCOUNT_NOT_ACTIVE` | One of the accounts is frozen |
| 422 | `CURRENCY_MISMATCH` | `currency` is not the currency of the source account |
| 422 | `FX_REQUIRED` | The currencies differ and there is no `fx` |
| 422 | `FX_NOT_ALLOWED` | The currencies are the same and there is an `fx` |
| 422 | `CREDIT_TOO_SMALL` | The converted amount is less than the smallest unit of the target currency |
| 422 | `INSUFFICIENT_FUNDS` | The source account does not cover `amount` |
| 500 | `INTERNAL_ERROR` | Unexpected failure |

A request can also be rejected before it reaches the endpoint. The body is the same, and its `code` is the name of the status:

| Status | `code` | When |
|---|---|---|
| 404 | `NOT_FOUND` | The address does not exist |
| 405 | `METHOD_NOT_ALLOWED` | The address does not accept that method |
| 415 | `UNSUPPORTED_MEDIA_TYPE` | The body is not sent as `application/json` |

### Order of the checks

A request can break several rules at once. The response carries the first one, in this order:

1. The request by itself: every 400.
2. Whether `operationId` was already completed. With the same data it returns the original response, and with different data a 409.
3. Both accounts exist.
4. Both accounts are active.
5. `currency` is the currency of the source account.
6. `fx` is present when the currencies differ, and absent when they do not.
7. The converted amount is not zero.
8. The source account has enough funds.

`operationId` goes before the accounts so that a retry gets its original response even if an account was frozen or emptied in between.
