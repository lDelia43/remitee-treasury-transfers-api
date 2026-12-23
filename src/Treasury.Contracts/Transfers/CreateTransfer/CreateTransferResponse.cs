namespace Treasury.Contracts.Transfers.CreateTransfer;

/// <param name="Id">Identifier of the ledger transaction.</param>
/// <param name="OperationId">The one sent in the request.</param>
/// <param name="Status">Always COMPLETED: a rejected transfer is not recorded.</param>
/// <param name="SourceAccountId">The debited account.</param>
/// <param name="TargetAccountId">The credited account.</param>
/// <param name="AmountDebited">In the source currency.</param>
/// <param name="AmountCredited">In the target currency.</param>
/// <param name="CreatedAt">Date and time of the transfer, in UTC.</param>
/// <example>
/// {
///   "id": "tx-7c0e2f64-1d3b-4a58-8e97-b5a0c6d4f213",
///   "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
///   "status": "COMPLETED",
///   "sourceAccountId": "ACC-USD-1",
///   "targetAccountId": "ACC-ARS-1",
///   "amountDebited": 100.00,
///   "amountCredited": 100000.00,
///   "createdAt": "2026-05-28T13:00:00.000Z"
/// }
/// </example>
public record CreateTransferResponse(
    string Id,
    Guid OperationId,
    string Status,
    string SourceAccountId,
    string TargetAccountId,
    decimal AmountDebited,
    decimal AmountCredited,
    DateTime CreatedAt);
