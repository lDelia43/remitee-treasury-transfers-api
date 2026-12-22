using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface IAccountRepository
{
    Task<Account?> GetById(string id);
    Task Update(Account account);
}
