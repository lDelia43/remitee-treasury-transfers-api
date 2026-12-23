using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly InMemoryStore _store;

    public AccountRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Account?> GetById(string id) => throw new NotImplementedException();

    public Task Update(Account account) => throw new NotImplementedException();
}
