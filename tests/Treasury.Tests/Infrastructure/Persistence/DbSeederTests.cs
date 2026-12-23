using ErrorOr;
using Microsoft.EntityFrameworkCore;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Infrastructure.Persistence;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Infrastructure.Persistence;

public class DbSeederTests : DatabaseTests
{
    public DbSeederTests(PostgresServer server) : base(server) { }

    [Fact]
    public async Task SeedAsync_Should_CreateTheSeedAccounts_WhenTheDatabaseIsNew()
    {
        var accounts = await NewRequest().Context.Accounts.ToListAsync(TestToken);

        Assert.Equal(
            [
                ("ACC-ARS-1", MoneyOf(1000000.00m, "ARS"), AccountStatus.Active),
                ("ACC-CLP-1", MoneyOf(0m, "CLP"), AccountStatus.Active),
                ("ACC-FROZEN", MoneyOf(9999.00m, "USD"), AccountStatus.Frozen),
                ("ACC-USD-1", MoneyOf(10000.00m, "USD"), AccountStatus.Active),
                ("ACC-USD-2", MoneyOf(500.00m, "USD"), AccountStatus.Active),
            ],
            accounts.Select(account => (account.Id, account.Balance, account.Status)).OrderBy(account => account.Id));
    }

    [Fact]
    public async Task SeedAsync_Should_KeepTheBalances_WhenTheApiStartsAgain()
    {
        var request = NewRequest();
        await request.UnitOfWork.Execute<Success>(async () =>
        {
            var (source, _) = await request.Accounts.GetForTransfer("ACC-USD-1", "ACC-USD-2");
            return source!.Debit(MoneyOf(100.00m, "USD"));
        }, TestToken);

        await DbSeeder.SeedAsync(Services);

        var account = await NewRequest().Context.Accounts.SingleAsync(account => account.Id == "ACC-USD-1", TestToken);
        Assert.Equal(MoneyOf(9900.00m, "USD"), account.Balance);
    }
}
