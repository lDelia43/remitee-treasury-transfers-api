using Treasury.Domain.ValueObjects;

namespace Treasury.Tests.Domain;

/// <summary>Shortcuts to create the values that the tests of the domain share.</summary>
internal static class DomainData
{
    public static Currency CurrencyOf(string code) => Currency.FromCode(code).Value;

    public static Money MoneyOf(decimal amount, string currency) => Money.Create(amount, CurrencyOf(currency)).Value;
}
