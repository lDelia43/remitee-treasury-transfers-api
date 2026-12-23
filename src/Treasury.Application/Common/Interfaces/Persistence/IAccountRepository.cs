using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface IAccountRepository
{
    /// <summary>
    /// Gives both accounts and locks them until the unit of work ends, so that another transfer that needs one of
    /// them waits. The unit of work saves what changes in them.
    /// </summary>
    Task<(Account? Source, Account? Target)> GetForTransfer(string sourceId, string targetId);
}
