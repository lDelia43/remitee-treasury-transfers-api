namespace Treasury.Contracts.Transfers.CreateTransfer;

public record CreateTransferRequest(
    Guid OperationId,
    string SourceAccountId,
    string TargetAccountId,
    decimal Amount,
    string Currency,
    decimal? Fx);
