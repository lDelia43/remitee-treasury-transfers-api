using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.ValueObjects;

namespace Treasury.Infrastructure.Persistence;

/// <summary>The accounts that exist when the API starts.</summary>
public static class SeedAccounts
{
    public static IReadOnlyList<AccountRow> Create() =>
    [
        new("ACC-USD-1", MoneyOf(10000.00m, Currency.USD), AccountStatus.Active),
        new("ACC-USD-2", MoneyOf(500.00m, Currency.USD), AccountStatus.Active),
        new("ACC-ARS-1", MoneyOf(1000000.00m, Currency.ARS), AccountStatus.Active),
        new("ACC-CLP-1", MoneyOf(0m, Currency.CLP), AccountStatus.Active),
        new("ACC-FROZEN", MoneyOf(9999.00m, Currency.USD), AccountStatus.Frozen),
    ];

    private static Money MoneyOf(decimal amount, Currency currency) => Money.Create(amount, currency).Value;
}
