using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface ILedgerTransactionRepository
{
    Task<LedgerTransaction?> GetByOperationId(Guid operationId);
    Task Add(LedgerTransaction transaction);
}
