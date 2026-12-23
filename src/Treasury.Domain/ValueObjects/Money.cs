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

    // TODO: enforce the decimals allowed by the currency.
    public static Money Create(decimal amount, Currency currency) => throw new NotImplementedException();

    // TODO: amount * fx, adjusted to the decimals of the target currency (rounding policy to be defined).
    public Money ConvertTo(Currency target, decimal fx) => throw new NotImplementedException();

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
