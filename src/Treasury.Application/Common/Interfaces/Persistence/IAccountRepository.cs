using Treasury.Application.Transfers.Common.CreateTransfer;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface IAccountRepository
{
    /// <summary>Both accounts stay locked until the unit of work ends.</summary>
    Task<TransferAccounts> GetForTransfer(string sourceId, string targetId);
}
