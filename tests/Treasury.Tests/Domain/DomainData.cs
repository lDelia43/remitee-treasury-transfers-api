using Treasury.Domain.ValueObjects;

namespace Treasury.Tests.Domain;

internal static class DomainData
{
    public static Currency CurrencyOf(string code) => Currency.FromCode(code).Value;

    public static Money MoneyOf(decimal amount, string currency) => Money.Create(amount, CurrencyOf(currency)).Value;
}
