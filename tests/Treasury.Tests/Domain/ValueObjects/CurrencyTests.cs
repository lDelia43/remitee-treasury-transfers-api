using Treasury.Domain.ValueObjects;

namespace Treasury.Tests.Domain.ValueObjects;

public class CurrencyTests
{
    [Theory]
    [InlineData("USD", 2)]
    [InlineData("ARS", 2)]
    [InlineData("CLP", 0)]
    public void FromCode_Should_ReturnTheCurrencyWithItsDecimals_WhenItIsSupported(string code, int decimals)
    {
        var currency = Currency.FromCode(code).Value;

        Assert.Equal(code, currency.Code);
        Assert.Equal(decimals, currency.Decimals);
    }

    [Theory]
    [InlineData("EUR")]
    [InlineData("usd")]
    public void FromCode_Should_ReturnUnsupportedCurrency_WhenItIsNotSupported(string code)
    {
        var currency = Currency.FromCode(code);

        Assert.Equal("UNSUPPORTED_CURRENCY", currency.FirstError.Code);
    }
}
