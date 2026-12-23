using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate.Enums;
using Treasury.Domain.Services;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Domain.Services;

public class TransferServiceTests
{
    private const string SOURCE_ID = "ACC-SOURCE";
    private const string TARGET_ID = "ACC-TARGET";

    private static readonly Guid OPERATION_ID = Guid.Parse("a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10");
    private static readonly DateTime CREATED_AT = new(2026, 5, 28, 13, 0, 0, DateTimeKind.Utc);

    // Amount in USD, target currency, fx and what is credited.
    public static TheoryData<decimal, string, decimal?, decimal> Transfers => new()
    {
        { 100.00m, "USD", null, 100.00m },
        { 100.00m, "ARS", 1000m, 100000.00m },
        { 10.55m, "CLP", 950.5m, 10027m },  // 10027.775
    };

    // Status of the source and the target, amount, its currency, target currency, fx and the error.
    // The source has 0.00 USD, and every case also breaks the rules that come after its own.
    // That way each one also proves that its rule is checked before the others.
    public static TheoryData<AccountStatus, AccountStatus, decimal, string, string, decimal?, string> Rejections => new()
    {
        { AccountStatus.Frozen, AccountStatus.Active, 10m, "ARS", "CLP", null, "ACCOUNT_NOT_ACTIVE" },
        { AccountStatus.Active, AccountStatus.Frozen, 10m, "ARS", "CLP", null, "ACCOUNT_NOT_ACTIVE" },
        { AccountStatus.Active, AccountStatus.Active, 10m, "ARS", "CLP", null, "CURRENCY_MISMATCH" },
        { AccountStatus.Active, AccountStatus.Active, 10m, "USD", "CLP", null, "FX_REQUIRED" },
        { AccountStatus.Active, AccountStatus.Active, 10m, "USD", "USD", 1m, "FX_NOT_ALLOWED" },
        { AccountStatus.Active, AccountStatus.Active, 0.01m, "USD", "CLP", 50m, "CREDIT_TOO_SMALL" },
        { AccountStatus.Active, AccountStatus.Active, 10m, "USD", "CLP", 950.5m, "INSUFFICIENT_FUNDS" },
    };

    [Theory]
    [MemberData(nameof(Transfers))]
    public void Execute_Should_DebitTheSource_AndCreditTheTarget(
        decimal amount, string targetCurrency, decimal? fx, decimal credited)
    {
        var source = new Account(SOURCE_ID, MoneyOf(1000.00m, "USD"), AccountStatus.Active);
        var target = new Account(TARGET_ID, MoneyOf(50m, targetCurrency), AccountStatus.Active);

        var result = TransferService.Execute(OPERATION_ID, source, target, MoneyOf(amount, "USD"), fx, CREATED_AT);

        Assert.False(result.IsError);
        Assert.Equal(MoneyOf(1000.00m - amount, "USD"), source.Balance);
        Assert.Equal(MoneyOf(50m + credited, targetCurrency), target.Balance);
    }

    [Fact]
    public void Execute_Should_RecordWhatWasMoved()
    {
        var source = new Account(SOURCE_ID, MoneyOf(1000.00m, "USD"), AccountStatus.Active);
        var target = new Account(TARGET_ID, MoneyOf(0m, "ARS"), AccountStatus.Active);

        var record = TransferService
            .Execute(OPERATION_ID, source, target, MoneyOf(100.00m, "USD"), 1000m, CREATED_AT).Value;

        Assert.StartsWith("tx-", record.Id);
        Assert.Equal(OPERATION_ID, record.OperationId);
        Assert.Equal(LedgerTransactionStatus.Completed, record.Status);
        Assert.Equal(SOURCE_ID, record.SourceAccountId);
        Assert.Equal(TARGET_ID, record.TargetAccountId);
        Assert.Equal(MoneyOf(100.00m, "USD"), record.AmountDebited);
        Assert.Equal(MoneyOf(100000.00m, "ARS"), record.AmountCredited);
        Assert.Equal(1000m, record.Fx);
        Assert.Equal(CREATED_AT, record.CreatedAt);
    }

    [Theory]
    [MemberData(nameof(Rejections))]
    public void Execute_Should_ReturnTheFirstError_AndMoveNothing_WhenARuleFails(
        AccountStatus sourceStatus,
        AccountStatus targetStatus,
        decimal amount,
        string currency,
        string targetCurrency,
        decimal? fx,
        string expectedCode)
    {
        var source = new Account(SOURCE_ID, MoneyOf(0m, "USD"), sourceStatus);
        var target = new Account(TARGET_ID, MoneyOf(500m, targetCurrency), targetStatus);

        var result = TransferService.Execute(OPERATION_ID, source, target, MoneyOf(amount, currency), fx, CREATED_AT);

        Assert.Equal(expectedCode, result.FirstError.Code);
        Assert.Equal(MoneyOf(0m, "USD"), source.Balance);
        Assert.Equal(MoneyOf(500m, targetCurrency), target.Balance);
    }

    [Fact]
    public void Execute_Should_ReturnSameAccount_WhenTheSourceIsAlsoTheTarget()
    {
        // Two objects for one account, as two reads of the store give. Saving both would create money.
        var source = new Account(SOURCE_ID, MoneyOf(100.00m, "USD"), AccountStatus.Active);
        var target = new Account(SOURCE_ID, MoneyOf(100.00m, "USD"), AccountStatus.Active);

        var result = TransferService.Execute(OPERATION_ID, source, target, MoneyOf(30.00m, "USD"), null, CREATED_AT);

        Assert.Equal("SAME_ACCOUNT", result.FirstError.Code);
        Assert.Equal(MoneyOf(100.00m, "USD"), source.Balance);
        Assert.Equal(MoneyOf(100.00m, "USD"), target.Balance);
    }
}
