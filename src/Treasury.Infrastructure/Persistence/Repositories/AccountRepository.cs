using Microsoft.EntityFrameworkCore;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(Account? Source, Account? Target)> GetForTransfer(string sourceId, string targetId)
    {
        string[] ids = [sourceId, targetId];

        // FOR UPDATE locks the accounts, and the order by id is what keeps two crossed transfers
        // from waiting for each other.
        var accounts = await _context.Accounts
            .FromSql($"""SELECT * FROM "Accounts" WHERE "Id" = ANY ({ids}) ORDER BY "Id" FOR UPDATE""")
            .ToDictionaryAsync(account => account.Id);

        return (accounts.GetValueOrDefault(sourceId), accounts.GetValueOrDefault(targetId));
    }
}
