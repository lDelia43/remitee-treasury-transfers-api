using Treasury.Domain.ValueObjects;

namespace Treasury.Tests.Domain.ValueObjects;

public class MoneyTests
{
    public static TheoryData<decimal, string> ValidAmounts => new()
    {
        { 100.00m, "USD" },
        { 0m, "CLP" },       // An empty account.
        { 100.00m, "CLP" },  // Its decimals are zeros, so the amount is whole.
    };

    public static TheoryData<decimal, string> InvalidAmounts => new()
    {
        { 10.555m, "USD" },
        { 0.5m, "CLP" },
        { -0.01m, "USD" },
    };

    // Each comment is the result before truncating.
    public static TheoryData<decimal, string, decimal, string, decimal> Conversions => new()
    {
        { 100.00m, "USD", 1000m, "ARS", 100000.00m },
        { 1.15m, "USD", 100m, "CLP", 115m },       // 115, but 114.99999999999999 with double.
        { 10.55m, "USD", 950.5m, "CLP", 10027m },  // 10027.775
        { 999.99m, "ARS", 0.001m, "USD", 0.99m },  // 0.99999
        { 0.01m, "USD", 50m, "CLP", 0m },          // 0.5. Rejecting it is up to the transfer.
    };

    public static TheoryData<decimal> InvalidFx => new()
    {
        0m,
        -1m,
        decimal.MaxValue,  // The converted amount does not fit in a decimal.
    };

    // What is taken from 100.00 USD, and what is left.
    public static TheoryData<decimal, decimal> Subtractions => new()
    {
        { 30.25m, 69.75m },
        { 100.00m, 0m },
    };

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    public void Create_Should_KeepTheAmount_WhenItFitsTheCurrency(decimal amount, string currency)
    {
        var money = Money.Create(amount, CurrencyOf(currency)).Value;

        Assert.Equal(amount, money.Amount);
        Assert.Equal(currency, money.Currency.Code);
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void Create_Should_ReturnInvalidAmount_WhenItIsNegativeOrHasTooManyDecimals(decimal amount, string currency)
    {
        var money = Money.Create(amount, CurrencyOf(currency));

        Assert.Equal("INVALID_AMOUNT", money.FirstError.Code);
    }

    [Theory]
    [MemberData(nameof(Conversions))]
    public void ConvertTo_Should_MultiplyByFx_AndTruncateToTheTargetCurrency(
        decimal amount, string currency, decimal fx, string target, decimal expected)
    {
        var converted = MoneyOf(amount, currency).ConvertTo(CurrencyOf(target), fx);

        Assert.Equal(MoneyOf(expected, target), converted.Value);
    }

    [Theory]
    [MemberData(nameof(InvalidFx))]
    public void ConvertTo_Should_ReturnInvalidFx_WhenItCannotConvertTheAmount(decimal fx)
    {
        var converted = MoneyOf(100.00m, "USD").ConvertTo(Currency.ARS, fx);

        Assert.Equal("INVALID_FX", converted.FirstError.Code);
    }

    [Fact]
    public void Add_Should_SumTheAmounts_WhenTheCurrencyIsTheSame()
    {
        var total = MoneyOf(100.50m, "USD").Add(MoneyOf(0.75m, "USD"));

        Assert.Equal(MoneyOf(101.25m, "USD"), total.Value);
    }

    [Theory]
    [MemberData(nameof(Subtractions))]
    public void Subtract_Should_LeaveTheRest_WhenThereIsEnough(decimal taken, decimal expected)
    {
        var rest = MoneyOf(100.00m, "USD").Subtract(MoneyOf(taken, "USD"));

        Assert.Equal(MoneyOf(expected, "USD"), rest.Value);
    }

    [Fact]
    public void Subtract_Should_ReturnInsufficientFunds_WhenItTakesMoreThanThereIs()
    {
        var rest = MoneyOf(100.00m, "USD").Subtract(MoneyOf(100.01m, "USD"));

        Assert.Equal("INSUFFICIENT_FUNDS", rest.FirstError.Code);
    }

    [Fact]
    public void AddAndSubtract_Should_ReturnCurrencyMismatch_WhenTheCurrenciesDiffer()
    {
        var dollars = MoneyOf(100.00m, "USD");
        var pesos = MoneyOf(50.00m, "ARS");

        Assert.Equal("CURRENCY_MISMATCH", dollars.Add(pesos).FirstError.Code);
        Assert.Equal("CURRENCY_MISMATCH", dollars.Subtract(pesos).FirstError.Code);
    }

    [Fact]
    public void Money_Should_BeEqual_OnlyWhenItsAmountAndItsCurrencyAre()
    {
        Assert.Equal(MoneyOf(100m, "USD"), MoneyOf(100.00m, "USD"));
        Assert.NotEqual(MoneyOf(100m, "USD"), MoneyOf(100.01m, "USD"));
        Assert.NotEqual(MoneyOf(100m, "USD"), MoneyOf(100m, "ARS"));
    }

    private static Currency CurrencyOf(string code) => Currency.FromCode(code).Value;

    private static Money MoneyOf(decimal amount, string currency) => Money.Create(amount, CurrencyOf(currency)).Value;
}
