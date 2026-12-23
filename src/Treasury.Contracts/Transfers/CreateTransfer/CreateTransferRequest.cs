namespace Treasury.Contracts.Transfers.CreateTransfer;

/// <param name="OperationId">UUID chosen by the client. It identifies the operation, so a retry is safe.</param>
/// <param name="SourceAccountId">The account to debit.</param>
/// <param name="TargetAccountId">The account to credit. It cannot be the source.</param>
/// <param name="Amount">Amount to debit, in the source currency.</param>
/// <param name="Currency">Currency of the source account: USD, ARS or CLP.</param>
/// <param name="Fx">Price of one unit of the source currency, in the target currency. Only between different currencies.</param>
/// <example>
/// {
///   "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
///   "sourceAccountId": "ACC-USD-1",
///   "targetAccountId": "ACC-ARS-1",
///   "amount": 100.00,
///   "currency": "USD",
///   "fx": 1000
/// }
/// </example>
public record CreateTransferRequest(
    Guid OperationId,
    string SourceAccountId,
    string TargetAccountId,
    decimal Amount,
    string Currency,
    decimal? Fx = null);
