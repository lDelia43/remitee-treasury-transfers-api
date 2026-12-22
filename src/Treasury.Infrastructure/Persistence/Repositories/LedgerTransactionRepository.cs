using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class LedgerTransactionRepository : ILedgerTransactionRepository
{
    private readonly InMemoryStore _store;

    public LedgerTransactionRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<LedgerTransaction?> GetByOperationId(Guid operationId) => throw new NotImplementedException();

    public Task Add(LedgerTransaction transaction) => throw new NotImplementedException();
}
