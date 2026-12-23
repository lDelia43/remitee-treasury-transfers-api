using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface IAccountRepository
{
    /// <summary>Both accounts stay locked until the unit of work ends.</summary>
    Task<(Account? Source, Account? Target)> GetForTransfer(string sourceId, string targetId);
}
