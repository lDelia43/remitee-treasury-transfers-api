using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class LedgerTransactionRepository : ILedgerTransactionRepository
{
    private readonly InMemoryUnitOfWork _unitOfWork;

    public LedgerTransactionRepository(InMemoryUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<LedgerTransaction?> GetByOperationId(Guid operationId)
    {
        return Task.FromResult(_unitOfWork.State.Transactions.GetValueOrDefault(operationId));
    }

    public Task Add(LedgerTransaction transaction)
    {
        var state = _unitOfWork.State;
        // Add throws if the operationId is already there, as a unique index would.
        _unitOfWork.State = state with { Transactions = state.Transactions.Add(transaction.OperationId, transaction) };
        return Task.CompletedTask;
    }
}
