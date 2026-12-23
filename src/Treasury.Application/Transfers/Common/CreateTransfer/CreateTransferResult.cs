using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Application.Transfers.Common.CreateTransfer;

public record CreateTransferResult(LedgerTransaction Transaction);
