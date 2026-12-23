using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Domain.AggregateModels.AccountAggregate;

public class AccountTests
{
    // What is debited from 100.00 USD, and what is left.
    public static TheoryData<decimal, decimal> Debits => new()
    {
        { 30.25m, 69.75m },
        { 100.00m, 0m },
    };

    public static TheoryData<AccountStatus, string, string> Rejections => new()
    {
        { AccountStatus.Frozen, "USD", "ACCOUNT_NOT_ACTIVE" },
        { AccountStatus.Active, "ARS", "CURRENCY_MISMATCH" },
    };

    [Theory]
    [MemberData(nameof(Debits))]
    public void Debit_Should_TakeTheAmountFromTheBalance_WhenThereIsEnough(decimal amount, decimal expected)
    {
        var account = AccountWith100Dollars(AccountStatus.Active);

        var result = account.Debit(MoneyOf(amount, "USD"));

        Assert.False(result.IsError);
        Assert.Equal(MoneyOf(expected, "USD"), account.Balance);
    }

    [Fact]
    public void Credit_Should_AddTheAmountToTheBalance()
    {
        var account = AccountWith100Dollars(AccountStatus.Active);

        var result = account.Credit(MoneyOf(50.25m, "USD"));

        Assert.False(result.IsError);
        Assert.Equal(MoneyOf(150.25m, "USD"), account.Balance);
    }

    [Fact]
    public void Debit_Should_ReturnInsufficientFunds_AndKeepTheBalance_WhenItIsLargerThanTheBalance()
    {
        var account = AccountWith100Dollars(AccountStatus.Active);

        var result = account.Debit(MoneyOf(100.01m, "USD"));

        Assert.Equal("INSUFFICIENT_FUNDS", result.FirstError.Code);
        Assert.Equal(MoneyOf(100.00m, "USD"), account.Balance);
    }

    [Theory]
    [MemberData(nameof(Rejections))]
    public void DebitAndCredit_Should_ReturnTheError_AndKeepTheBalance_WhenARuleFails(
        AccountStatus status, string currency, string expectedCode)
    {
        var account = AccountWith100Dollars(status);
        var amount = MoneyOf(10.00m, currency);

        Assert.Equal(expectedCode, account.Debit(amount).FirstError.Code);
        Assert.Equal(expectedCode, account.Credit(amount).FirstError.Code);
        Assert.Equal(MoneyOf(100.00m, "USD"), account.Balance);
    }

    private static Account AccountWith100Dollars(AccountStatus status) =>
        new("ACC-USD-1", MoneyOf(100.00m, "USD"), status);
}
