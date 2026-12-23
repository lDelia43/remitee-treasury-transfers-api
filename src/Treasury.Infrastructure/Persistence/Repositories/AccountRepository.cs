using Microsoft.EntityFrameworkCore;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Application.Transfers.Common.CreateTransfer;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TransferAccounts> GetForTransfer(string sourceId, string targetId)
    {
        string[] ids = [sourceId, targetId];

        // Always in the same order, so that two crossed transfers cannot wait for each other.
        var accounts = await _context.Accounts
            .FromSql($"""SELECT * FROM "Accounts" WHERE "Id" = ANY ({ids}) ORDER BY "Id" FOR UPDATE""")
            .ToDictionaryAsync(account => account.Id);

        return new TransferAccounts(accounts.GetValueOrDefault(sourceId), accounts.GetValueOrDefault(targetId));
    }
}
