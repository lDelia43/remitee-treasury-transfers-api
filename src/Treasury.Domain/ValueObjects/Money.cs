using ErrorOr;
using Treasury.Domain.Errors;
using Treasury.Domain.Models;

namespace Treasury.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static ErrorOr<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0 || amount != Truncate(amount, currency))
        {
            return DomainErrors.INVALID_AMOUNT;
        }
        return new Money(amount, currency);
    }

    public static ErrorOr<Money> Create(decimal amount, string currencyCode) =>
        Currency.FromCode(currencyCode).Then(currency => Create(amount, currency));

    public ErrorOr<Money> ConvertTo(Currency target, decimal fx)
    {
        if (fx <= 0)
        {
            return DomainErrors.INVALID_FX;
        }
        try
        {
            return new Money(Truncate(Amount * fx, target), target);
        }
        catch (OverflowException)
        {
            return DomainErrors.INVALID_FX;
        }
    }

    public ErrorOr<Money> Add(Money other)
    {
        if (other.Currency != Currency)
        {
            return DomainErrors.CURRENCY_MISMATCH;
        }
        return new Money(Amount + other.Amount, Currency);
    }

    public ErrorOr<Money> Subtract(Money other)
    {
        if (other.Currency != Currency)
        {
            return DomainErrors.CURRENCY_MISMATCH;
        }
        if (other.Amount > Amount)
        {
            return DomainErrors.INSUFFICIENT_FUNDS;
        }
        return new Money(Amount - other.Amount, Currency);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    private static decimal Truncate(decimal amount, Currency currency) =>
        decimal.Round(amount, currency.Decimals, MidpointRounding.ToZero);
}
