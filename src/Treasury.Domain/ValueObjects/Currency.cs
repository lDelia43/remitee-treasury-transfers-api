using Treasury.Domain.Models;

namespace Treasury.Domain.ValueObjects;

public sealed class Currency : ValueObject
{
    public static readonly Currency USD = new("USD", 2);
    public static readonly Currency ARS = new("ARS", 2);
    public static readonly Currency CLP = new("CLP", 0);

    public string Code { get; }
    public int Decimals { get; }

    private Currency(string code, int decimals)
    {
        Code = code;
        Decimals = decimals;
    }

    // TODO: resolve a currency from its code.
    public static Currency FromCode(string code) => throw new NotImplementedException();

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }
}
