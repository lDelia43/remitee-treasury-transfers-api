using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Treasury.Domain.ValueObjects;

namespace Treasury.Infrastructure.Persistence.Configurations;

/// <summary>Stores a Money in two columns of its owner: the amount, and the code of its currency.</summary>
internal static class MoneyMapping
{
    public static void Configure(ComplexPropertyBuilder<Money> builder)
    {
        builder.Property(money => money.Amount);

        builder.Property(money => money.Currency)
            .HasConversion(
                currency => currency.Code,
                code => Currency.FromCode(code).Value);
    }
}
