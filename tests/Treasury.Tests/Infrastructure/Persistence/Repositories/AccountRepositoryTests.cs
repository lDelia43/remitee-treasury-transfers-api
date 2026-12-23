using ErrorOr;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Infrastructure;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Infrastructure.Persistence.Repositories;

public class AccountRepositoryTests
{
    private const string ACCOUNT_ID = "ACC-USD-2";

    private readonly RequestServices _request = RequestServices.From(
        new ServiceCollection().AddInfrastructure().BuildServiceProvider());

    public static TheoryData<string, decimal, string, AccountStatus> Seed => new()
    {
        { "ACC-USD-1", 10000.00m, "USD", AccountStatus.Active },
        { "ACC-USD-2", 500.00m, "USD", AccountStatus.Active },
        { "ACC-ARS-1", 1000000.00m, "ARS", AccountStatus.Active },
        { "ACC-CLP-1", 0m, "CLP", AccountStatus.Active },
        { "ACC-FROZEN", 9999.00m, "USD", AccountStatus.Frozen },
    };

    [Theory]
    [MemberData(nameof(Seed))]
    public async Task GetById_Should_ReturnTheSeedAccount_WhenNothingHasChanged(
        string id, decimal balance, string currency, AccountStatus status)
    {
        var account = await _request.Accounts.GetById(id);

        Assert.Equal(id, account?.Id);
        Assert.Equal(MoneyOf(balance, currency), account?.Balance);
        Assert.Equal(status, account?.Status);
    }

    [Fact]
    public async Task GetById_Should_ReturnNull_WhenTheAccountDoesNotExist()
    {
        Assert.Null(await _request.Accounts.GetById("ACC-NONE"));
    }

    [Fact]
    public async Task GetByIdAndUpdate_Should_WorkWithCopies_SoThatOnlyUpdateSaves()
    {
        await _request.UnitOfWork.Execute<Success>(async () =>
        {
            var account = await _request.Accounts.GetById(ACCOUNT_ID);
            account!.Debit(MoneyOf(100.00m, "USD"));
            Assert.Equal(MoneyOf(500.00m, "USD"), (await _request.Accounts.GetById(ACCOUNT_ID))!.Balance);

            await _request.Accounts.Update(account);
            account.Debit(MoneyOf(100.00m, "USD"));
            Assert.Equal(MoneyOf(400.00m, "USD"), (await _request.Accounts.GetById(ACCOUNT_ID))!.Balance);
            return Result.Success;
        }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Update_Should_Throw_WhenItIsOutsideAUnitOfWork()
    {
        var account = await _request.Accounts.GetById(ACCOUNT_ID);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _request.Accounts.Update(account!));
    }
}
