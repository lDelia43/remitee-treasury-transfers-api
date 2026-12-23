using Treasury.Domain.AggregateModels.LedgerTransactionAggregate.Enums;
using Treasury.Domain.Models;
using Treasury.Domain.ValueObjects;

namespace Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

/// <summary>Immutable, auditable record of a transfer.</summary>
public sealed class LedgerTransaction : AggregateRoot<string>
{
    /// <summary>Idempotency key provided by the client.</summary>
    public Guid OperationId { get; }
    public string SourceAccountId { get; } = null!;
    public string TargetAccountId { get; } = null!;
    public Money AmountDebited { get; } = null!;
    public Money AmountCredited { get; } = null!;
    public decimal? Fx { get; }
    public LedgerTransactionStatus Status { get; }
    public DateTime CreatedAt { get; }

    public LedgerTransaction(
        string id,
        Guid operationId,
        string sourceAccountId,
        string targetAccountId,
        Money amountDebited,
        Money amountCredited,
        decimal? fx,
        DateTime createdAt)
        : base(id)
    {
        OperationId = operationId;
        SourceAccountId = sourceAccountId;
        TargetAccountId = targetAccountId;
        AmountDebited = amountDebited;
        AmountCredited = amountCredited;
        Fx = fx;
        Status = LedgerTransactionStatus.Completed;
        CreatedAt = createdAt;
    }

    private LedgerTransaction() { }
}
