using ErrorOr;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.Errors;
using Treasury.Domain.ValueObjects;

namespace Treasury.Domain.Services;

/// <summary>Moves funds between two accounts. It holds the rules that neither of them can check alone.</summary>
public static class TransferService
{
    // The order of the checks is part of the contract, in docs/API.md.
    public static ErrorOr<LedgerTransaction> Execute(
        Guid operationId,
        Account source,
        Account target,
        Money amount,
        decimal? fx,
        DateTime createdAt)
    {
        if (source == target)
        {
            return DomainErrors.SAME_ACCOUNT;
        }
        if (!source.IsActive || !target.IsActive)
        {
            return DomainErrors.ACCOUNT_NOT_ACTIVE;
        }
        if (amount.Currency != source.Balance.Currency)
        {
            return DomainErrors.CURRENCY_MISMATCH;
        }
        var credited = GetAmountToCredit(amount, target.Balance.Currency, fx);
        if (credited.IsError)
        {
            return credited.Errors;
        }
        if (credited.Value.Amount == 0)
        {
            return DomainErrors.CREDIT_TOO_SMALL;
        }
        var movement = source.Debit(amount).Then(_ => target.Credit(credited.Value));
        if (movement.IsError)
        {
            return movement.Errors;
        }
        return new LedgerTransaction(
            $"tx-{Guid.NewGuid()}",
            operationId,
            source.Id,
            target.Id,
            amount,
            credited.Value,
            fx,
            createdAt);
    }

    private static ErrorOr<Money> GetAmountToCredit(Money amount, Currency target, decimal? fx)
    {
        if (amount.Currency == target)
        {
            return fx is null ? amount : DomainErrors.FX_NOT_ALLOWED;
        }
        return fx is null ? DomainErrors.FX_REQUIRED : amount.ConvertTo(target, fx.Value);
    }
}
