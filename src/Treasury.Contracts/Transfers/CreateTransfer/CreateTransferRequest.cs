namespace Treasury.Contracts.Transfers.CreateTransfer;

/// <example>
/// { "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10", "sourceAccountId": "ACC-USD-1",
///   "targetAccountId": "ACC-ARS-1", "amount": 100.00, "currency": "USD", "fx": 1000 }
/// </example>
public record CreateTransferRequest(
    Guid OperationId,
    string SourceAccountId,
    string TargetAccountId,
    decimal Amount,
    string Currency,
    decimal? Fx = null);
