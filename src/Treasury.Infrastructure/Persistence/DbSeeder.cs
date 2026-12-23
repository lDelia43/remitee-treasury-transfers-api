using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.ValueObjects;

namespace Treasury.Infrastructure.Persistence;

/// <summary>Creates the tables and, only the first time, the seed accounts.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Accounts.AnyAsync())
        {
            return;
        }
        context.Accounts.AddRange(
            new Account("ACC-USD-1", MoneyOf(10000.00m, Currency.USD), AccountStatus.Active),
            new Account("ACC-USD-2", MoneyOf(500.00m, Currency.USD), AccountStatus.Active),
            new Account("ACC-ARS-1", MoneyOf(1000000.00m, Currency.ARS), AccountStatus.Active),
            new Account("ACC-CLP-1", MoneyOf(0m, Currency.CLP), AccountStatus.Active),
            new Account("ACC-FROZEN", MoneyOf(9999.00m, Currency.USD), AccountStatus.Frozen));
        await context.SaveChangesAsync();
    }

    private static Money MoneyOf(decimal amount, Currency currency) => Money.Create(amount, currency).Value;
}
