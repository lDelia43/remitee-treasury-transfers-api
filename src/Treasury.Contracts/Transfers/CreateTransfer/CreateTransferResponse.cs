namespace Treasury.Contracts.Transfers.CreateTransfer;

public record CreateTransferResponse(
    string Id,
    Guid OperationId,
    string Status,
    string SourceAccountId,
    string TargetAccountId,
    decimal AmountDebited,
    decimal AmountCredited,
    DateTime CreatedAt);
