using ErrorOr;
using Treasury.Domain.Errors;
using Treasury.Domain.Models;

namespace Treasury.Domain.ValueObjects;

public sealed class Currency : ValueObject
{
    public static readonly Currency USD = new("USD", 2);
    public static readonly Currency ARS = new("ARS", 2);
    public static readonly Currency CLP = new("CLP", 0);

    private static readonly Currency[] SUPPORTED = [USD, ARS, CLP];

    public string Code { get; }
    public int Decimals { get; }

    private Currency(string code, int decimals)
    {
        Code = code;
        Decimals = decimals;
    }

    public static ErrorOr<Currency> FromCode(string code)
    {
        var currency = SUPPORTED.FirstOrDefault(c => c.Code == code);
        if (currency is null)
        {
            return DomainErrors.UNSUPPORTED_CURRENCY;
        }
        return currency;
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }
}
