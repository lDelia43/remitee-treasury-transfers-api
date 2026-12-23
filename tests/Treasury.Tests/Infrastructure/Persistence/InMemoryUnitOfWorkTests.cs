using ErrorOr;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.Services;
using Treasury.Infrastructure;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Infrastructure.Persistence;

public class InMemoryUnitOfWorkTests
{
    private const string SOURCE_ID = "ACC-USD-2";
    private const string TARGET_ID = "ACC-USD-1";
    private const decimal SOURCE_BALANCE = 500.00m;
    private const decimal TARGET_BALANCE = 10000.00m;
    private const decimal AMOUNT = 50.00m;
    private const int TIMEOUT = 5000;

    private readonly ServiceProvider _container = new ServiceCollection().AddInfrastructure().BuildServiceProvider();

    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Execute_Should_SaveEveryChange_WhenTheOperationSucceeds()
    {
        var request = NewRequest();

        var record = await request.UnitOfWork.Execute(() => Transfer(request), TestToken);

        await AssertBalances(NewRequest(), SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT);
        Assert.Equal(record.Value, await NewRequest().Transactions.GetByOperationId(record.Value.OperationId));
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationReturnsAnError()
    {
        var request = NewRequest();
        var operationId = Guid.NewGuid();

        var result = await request.UnitOfWork.Execute<LedgerTransaction>(async () =>
        {
            await Transfer(request, operationId);
            return Error.Failure();
        }, TestToken);

        Assert.True(result.IsError);
        await AssertNothingWasSaved(request, operationId);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationThrows()
    {
        var request = NewRequest();
        var operationId = Guid.NewGuid();

        await Assert.ThrowsAsync<InvalidOperationException>(() => request.UnitOfWork.Execute<LedgerTransaction>(async () =>
        {
            await Transfer(request, operationId);
            throw new InvalidOperationException();
        }, TestToken));

        await AssertNothingWasSaved(request, operationId);
    }

    [Fact]
    public async Task Execute_Should_SaveNothing_WhenTheOperationIdIsAlreadyRecorded()
    {
        var operationId = Guid.NewGuid();
        var first = NewRequest();
        var repeated = NewRequest();
        await first.UnitOfWork.Execute(() => Transfer(first, operationId), TestToken);

        await Assert.ThrowsAsync<ArgumentException>(
            () => repeated.UnitOfWork.Execute(() => Transfer(repeated, operationId), TestToken));

        await AssertBalances(NewRequest(), SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task Execute_Should_LetTheNextOperationIn_WhenOneFails()
    {
        var request = NewRequest();
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => request.UnitOfWork.Execute<Success>(() => throw new InvalidOperationException(), TestToken));

        var next = await request.UnitOfWork.Execute(() => Transfer(request), TestToken);

        Assert.False(next.IsError);
    }

    [Fact]
    public async Task Execute_Should_HideItsChanges_UntilItEnds()
    {
        var request = NewRequest();

        await request.UnitOfWork.Execute<Success>(async () =>
        {
            await Transfer(request);
            await AssertBalances(NewRequest(), SOURCE_BALANCE, TARGET_BALANCE);
            return Result.Success;
        }, TestToken);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task Execute_Should_ApplyOnlyTheDebitsThatFit_WhenSeveralRunAtTheSameTime()
    {
        // The gate opens once all of them have started. Without the lock, they would all read the same balance.
        var gate = new TaskCompletionSource();
        var transfers = Enumerable.Range(0, 20).Select(_ => NewRequest())
            .Select(request => request.UnitOfWork.Execute(() => Transfer(request, gate: gate.Task), TestToken))
            .ToList();
        gate.SetResult();

        var results = await Task.WhenAll(transfers);

        Assert.Equal(10, results.Count(result => !result.IsError));
        Assert.All(
            results.Where(result => result.IsError),
            result => Assert.Equal("INSUFFICIENT_FUNDS", result.FirstError.Code));
        await AssertBalances(NewRequest(), 0m, TARGET_BALANCE + SOURCE_BALANCE);
    }

    [Fact(Timeout = TIMEOUT)]
    public async Task Execute_Should_NotRun_WhenItIsCancelledWhileItWaits()
    {
        var gate = new TaskCompletionSource();
        var running = NewRequest();
        var waiting = NewRequest();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestToken);
        var first = running.UnitOfWork.Execute(() => Transfer(running, gate: gate.Task), TestToken);
        var second = waiting.UnitOfWork.Execute(() => Transfer(waiting), cancellation.Token);

        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => second);
        gate.SetResult();
        await first;

        await AssertBalances(NewRequest(), SOURCE_BALANCE - AMOUNT, TARGET_BALANCE + AMOUNT);
    }

    private RequestServices NewRequest() => RequestServices.From(_container);

    // What a transfer does inside its unit of work. The gate holds it between the reads and the writes.
    private static async Task<ErrorOr<LedgerTransaction>> Transfer(
        RequestServices request, Guid? operationId = null, Task? gate = null)
    {
        var source = await request.Accounts.GetById(SOURCE_ID);
        var target = await request.Accounts.GetById(TARGET_ID);
        await (gate ?? Task.CompletedTask);
        var record = TransferService.Execute(
            operationId ?? Guid.NewGuid(), source!, target!, MoneyOf(AMOUNT, "USD"), null, DateTime.UtcNow);
        if (!record.IsError)
        {
            await request.Accounts.Update(source!);
            await request.Accounts.Update(target!);
            await request.Transactions.Add(record.Value);
        }
        return record;
    }

    private static async Task AssertBalances(RequestServices request, decimal source, decimal target)
    {
        Assert.Equal(MoneyOf(source, "USD"), (await request.Accounts.GetById(SOURCE_ID))!.Balance);
        Assert.Equal(MoneyOf(target, "USD"), (await request.Accounts.GetById(TARGET_ID))!.Balance);
    }

    // Neither the request that failed nor a later one can see the dropped changes.
    private async Task AssertNothingWasSaved(RequestServices failed, Guid operationId)
    {
        await AssertBalances(failed, SOURCE_BALANCE, TARGET_BALANCE);
        await AssertBalances(NewRequest(), SOURCE_BALANCE, TARGET_BALANCE);
        Assert.Null(await NewRequest().Transactions.GetByOperationId(operationId));
    }
}
