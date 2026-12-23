using ErrorOr;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.Errors;
using Treasury.Domain.ValueObjects;

namespace Treasury.Domain.Services;

public static class TransferService
{
    public static ErrorOr<LedgerTransaction> Execute(
        Guid operationId,
        Account source,
        Account target,
        Money amount,
        decimal? fx,
        DateTime createdAt)
    {
        if (source == target)
            return DomainErrors.SAME_ACCOUNT;

        if (!source.IsActive || !target.IsActive)
            return DomainErrors.ACCOUNT_NOT_ACTIVE;

        if (amount.Currency != source.Balance.Currency)
            return DomainErrors.CURRENCY_MISMATCH;

        var credited = GetAmountToCredit(amount, target.Balance.Currency, fx);
        if (credited.IsError)
            return credited.Errors;

        if (credited.Value.Amount == 0)
            return DomainErrors.CREDIT_TOO_SMALL;

        var debit = source.Debit(amount);
        if (debit.IsError)
            return debit.Errors;

        var credit = target.Credit(credited.Value);
        if (credit.IsError)
            return credit.Errors;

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
        var sameCurrency = amount.Currency == target;
        if (sameCurrency && fx is not null)
            return DomainErrors.FX_NOT_ALLOWED;

        if (sameCurrency)
            return amount;

        if (fx is null)
            return DomainErrors.FX_REQUIRED;

        return amount.ConvertTo(target, fx.Value);
    }
}
