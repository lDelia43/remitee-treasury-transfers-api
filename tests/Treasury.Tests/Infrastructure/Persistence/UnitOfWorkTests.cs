using ErrorOr;
using Microsoft.EntityFrameworkCore;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.Services;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Infrastructure.Persistence;

public class UnitOfWorkTests : DatabaseTests
{
    private const string SOURCE_ID = "ACC-USD-2";
    private const string TARGET_ID = "ACC-USD-1";
    private const decimal SOURCE_BALANCE = 500.00m;
    private const decimal TARGET_BALANCE = 10000.00m;
    private const decimal AMOUNT = 50.00m;

    public UnitOfWorkTests(PostgresServer server) : base(server) { }

    [Fact]
    public async Task Execute_Should_SaveEveryChange_WhenTheOperationSucceeds()
    {
        var request = NewRequest();

        await request.UnitOfWork.Execute(() => Transfer(request), TestToken);

        await AssertSaved(SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT, transactions: 1);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationReturnsAnError()
    {
        var request = NewRequest();

        var result = await request.UnitOfWork.Execute<LedgerTransaction>(async () =>
        {
            await Transfer(request);
            return Error.Failure();
        }, TestToken);

        Assert.True(result.IsError);
        await AssertSaved(SOURCE_BALANCE, TARGET_BALANCE, transactions: 0);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationThrows()
    {
        var request = NewRequest();

        await Assert.ThrowsAsync<InvalidOperationException>(() => request.UnitOfWork.Execute<LedgerTransaction>(async () =>
        {
            await Transfer(request);
            throw new InvalidOperationException();
        }, TestToken));

        await AssertSaved(SOURCE_BALANCE, TARGET_BALANCE, transactions: 0);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheRequestIsCancelled()
    {
        var request = NewRequest();
        using var cancellation = new CancellationTokenSource();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request.UnitOfWork.Execute(async () =>
        {
            var record = await Transfer(request);
            await cancellation.CancelAsync();
            return record;
        }, cancellation.Token));

        await AssertSaved(SOURCE_BALANCE, TARGET_BALANCE, transactions: 0);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationIdIsAlreadyRecorded()
    {
        var operationId = Guid.NewGuid();
        var first = NewRequest();
        var repeated = NewRequest();
        await first.UnitOfWork.Execute(() => Transfer(first, operationId: operationId), TestToken);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => repeated.UnitOfWork.Execute(() => Transfer(repeated, operationId: operationId), TestToken));

        await AssertSaved(SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT, transactions: 1);
    }

    [Fact]
    public async Task Execute_Should_ForgetAFailedOperation_WhenTheSameRequestRunsAnother()
    {
        var request = NewRequest();
        await request.UnitOfWork.Execute<Success>(async () =>
        {
            await Transfer(request);
            return Error.Failure();
        }, TestToken);

        await request.UnitOfWork.Execute(() => Transfer(request), TestToken);

        await AssertSaved(SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT, transactions: 1);
    }

    [Fact]
    public async Task Execute_Should_ApplyOnlyTheDebitsThatFit_WhenSeveralRunAtTheSameTime()
    {
        // Without the locks, the pause is long enough for all of them to read the same balance.
        var pause = Task.Delay(300, TestToken);

        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Run(SOURCE_ID, TARGET_ID, pause)));

        Assert.Equal(10, results.Count(result => !result.IsError));
        Assert.All(
            results.Where(result => result.IsError),
            result => Assert.Equal("INSUFFICIENT_FUNDS", result.FirstError.Code));
        await AssertSaved(0m, TARGET_BALANCE + SOURCE_BALANCE, transactions: 10);
    }

    [Fact]
    public async Task Execute_Should_FinishEveryTransfer_WhenTheyCross()
    {
        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(number => number % 2 == 0
            ? Run(SOURCE_ID, TARGET_ID)
            : Run(TARGET_ID, SOURCE_ID)));

        Assert.DoesNotContain(results, result => result.IsError);
        await AssertSaved(SOURCE_BALANCE, TARGET_BALANCE, transactions: 20);
    }

    private Task<ErrorOr<LedgerTransaction>> Run(string sourceId, string targetId, Task? pause = null)
    {
        var request = NewRequest();
        return request.UnitOfWork.Execute(() => Transfer(request, sourceId, targetId, pause: pause), TestToken);
    }

    // What a transfer does inside its unit of work. The pause is between the reads and the writes.
    private static async Task<ErrorOr<LedgerTransaction>> Transfer(
        RequestServices request,
        string sourceId = SOURCE_ID,
        string targetId = TARGET_ID,
        Guid? operationId = null,
        Task? pause = null)
    {
        var (source, target) = await request.Accounts.GetForTransfer(sourceId, targetId);
        await (pause ?? Task.CompletedTask);
        var record = TransferService.Execute(
            operationId ?? Guid.NewGuid(), source!, target!, MoneyOf(AMOUNT, "USD"), null, DateTime.UtcNow);
        if (!record.IsError)
        {
            await request.Transactions.Add(record.Value);
        }
        return record;
    }

    private async Task AssertSaved(decimal source, decimal target, int transactions)
    {
        var context = NewRequest().Context;
        var balances = await context.Accounts.ToDictionaryAsync(account => account.Id, account => account.Balance, TestToken);

        Assert.Equal(MoneyOf(source, "USD"), balances[SOURCE_ID]);
        Assert.Equal(MoneyOf(target, "USD"), balances[TARGET_ID]);
        Assert.Equal(transactions, await context.LedgerTransactions.CountAsync(TestToken));
    }
}
