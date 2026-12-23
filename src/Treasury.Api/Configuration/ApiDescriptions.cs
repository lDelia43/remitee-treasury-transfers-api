namespace Treasury.Api.Configuration;

public static class ApiDescriptions
{
    public const string INTRODUCTION = """
        Moves funds between the internal accounts of a treasury, in USD, ARS and CLP.

        - **All or nothing.** A transfer debits one account and credits the other, or changes nothing.
        - **Safe to retry.** The same `operationId` never moves the money twice.
        - **Between currencies.** The client sends the exchange rate in `fx`.

        ### Accounts to try it

        | Account | Currency | Initial balance | Status |
        |---|---|---|---|
        | `ACC-USD-1` | USD | 10000.00 | Active |
        | `ACC-USD-2` | USD | 500.00 | Active |
        | `ACC-ARS-1` | ARS | 1000000.00 | Active |
        | `ACC-CLP-1` | CLP | 0 | Active |
        | `ACC-FROZEN` | USD | 9999.00 | Frozen |

        They are fictional, and every transfer changes their balances.
        """;

    public const string CREATE_TRANSFER = """
        Debits `amount` from the source account and credits it to the target account.

        - `currency` is the currency of the source account.
        - `fx` is the price of one unit of the source currency in the target currency. It is required between different currencies, and rejected between equal ones.
        - The credited amount is `amount × fx`, without the decimals that the target currency does not have.
        - `operationId` is a UUID chosen by the client. Sending the same request again returns the original transfer, and using it with other data returns a `409`. Use a new one for each transfer.

        When a transfer is rejected, no balance changes and `code` says why.
        """;
}
