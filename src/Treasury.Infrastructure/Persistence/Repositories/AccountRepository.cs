using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly InMemoryUnitOfWork _unitOfWork;

    public AccountRepository(InMemoryUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<Account?> GetById(string id)
    {
        var row = _unitOfWork.State.Accounts.GetValueOrDefault(id);
        return Task.FromResult(row is null ? null : new Account(row.Id, row.Balance, row.Status));
    }

    public Task Update(Account account)
    {
        var state = _unitOfWork.State;
        var row = new AccountRow(account.Id, account.Balance, account.Status);
        _unitOfWork.State = state with { Accounts = state.Accounts.SetItem(row.Id, row) };
        return Task.CompletedTask;
    }
}
