using Microsoft.EntityFrameworkCore;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class LedgerTransactionRepository : ILedgerTransactionRepository
{
    private readonly ApplicationDbContext _context;

    public LedgerTransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LedgerTransaction?> GetByOperationId(Guid operationId)
    {
        return await _context.LedgerTransactions
            .SingleOrDefaultAsync(transaction => transaction.OperationId == operationId);
    }

    public async Task Add(LedgerTransaction transaction)
    {
        await _context.LedgerTransactions.AddAsync(transaction);
    }
}
