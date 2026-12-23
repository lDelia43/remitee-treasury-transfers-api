using ErrorOr;
using Moq;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Application.Transfers.Commands.CreateTransfer;
using Treasury.Application.Transfers.Common.CreateTransfer;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate.Enums;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Application.Transfers.Commands.CreateTransfer;

public class CreateTransferCommandHandlerTests
{
    private const string SOURCE_ID = "ACC-SOURCE";
    private const string TARGET_ID = "ACC-TARGET";

    private static readonly Guid OPERATION_ID = Guid.Parse("a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10");

    private readonly Mock<IAccountRepository> _accountRepository = new();
    private readonly Mock<ILedgerTransactionRepository> _ledgerTransactionRepository = new();
    private readonly CreateTransferCommandHandler _handler;

    public CreateTransferCommandHandlerTests()
    {
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork
            .Setup(unit => unit.Execute(It.IsAny<Func<Task<ErrorOr<CreateTransferResult>>>>(), It.IsAny<CancellationToken>()))
            .Returns((Func<Task<ErrorOr<CreateTransferResult>>> operation, CancellationToken _) => operation());

        _handler = new CreateTransferCommandHandler(
            _accountRepository.Object, _ledgerTransactionRepository.Object, unitOfWork.Object);
    }

    public static TheoryData<decimal, string, decimal?, decimal> Transfers => new()
    {
        { 100.00m, "USD", null, 100.00m },
        { 100.00m, "ARS", 1000m, 100000.00m },
        { 10.55m, "CLP", 950.5m, 10027m },
    };

    // Each case also breaks the rules that come after its own, which proves the order of the checks.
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
    public async Task Handle_Should_DebitTheSource_AndCreditTheTarget(
        decimal amount, string targetCurrency, decimal? fx, decimal credited)
    {
        var source = new Account(SOURCE_ID, MoneyOf(1000.00m, "USD"), AccountStatus.Active);
        var target = new Account(TARGET_ID, MoneyOf(50m, targetCurrency), AccountStatus.Active);

        var result = await Transfer(source, target, amount, "USD", fx);

        Assert.False(result.IsError);
        Assert.Equal(MoneyOf(1000.00m - amount, "USD"), source.Balance);
        Assert.Equal(MoneyOf(50m + credited, targetCurrency), target.Balance);
    }

    [Fact]
    public async Task Handle_Should_RecordWhatWasMoved()
    {
        var source = new Account(SOURCE_ID, MoneyOf(1000.00m, "USD"), AccountStatus.Active);
        var target = new Account(TARGET_ID, MoneyOf(0m, "ARS"), AccountStatus.Active);

        var record = (await Transfer(source, target, 100.00m, "USD", 1000m)).Value.Transaction;

        Assert.StartsWith("tx-", record.Id);
        Assert.Equal(OPERATION_ID, record.OperationId);
        Assert.Equal(LedgerTransactionStatus.Completed, record.Status);
        Assert.Equal(SOURCE_ID, record.SourceAccountId);
        Assert.Equal(TARGET_ID, record.TargetAccountId);
        Assert.Equal(MoneyOf(100.00m, "USD"), record.AmountDebited);
        Assert.Equal(MoneyOf(100000.00m, "ARS"), record.AmountCredited);
        Assert.Equal(1000m, record.Fx);
        Assert.Equal(0, record.CreatedAt.Ticks % TimeSpan.TicksPerMillisecond);
        _ledgerTransactionRepository.Verify(repository => repository.Add(record), Times.Once);
    }

    [Theory]
    [MemberData(nameof(Rejections))]
    public async Task Handle_Should_ReturnTheFirstError_AndMoveNothing_WhenARuleFails(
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

        var result = await Transfer(source, target, amount, currency, fx);

        Assert.Equal(expectedCode, result.FirstError.Code);
        Assert.Equal(MoneyOf(0m, "USD"), source.Balance);
        Assert.Equal(MoneyOf(500m, targetCurrency), target.Balance);
        _ledgerTransactionRepository.Verify(repository => repository.Add(It.IsAny<LedgerTransaction>()), Times.Never);
    }

    private Task<ErrorOr<CreateTransferResult>> Transfer(
        Account source, Account target, decimal amount, string currency, decimal? fx)
    {
        _accountRepository
            .Setup(repository => repository.GetForTransfer(source.Id, target.Id))
            .ReturnsAsync(new TransferAccounts(source, target));

        return _handler.Handle(
            new CreateTransferCommand(OPERATION_ID, source.Id, target.Id, amount, currency, fx),
            TestContext.Current.CancellationToken);
    }
}
