using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Application.Transfers.Common.CreateTransfer;

public record TransferAccounts(Account? Source, Account? Target);
