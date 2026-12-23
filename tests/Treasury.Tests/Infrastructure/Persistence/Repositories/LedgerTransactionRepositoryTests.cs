using ErrorOr;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using static Treasury.Tests.Domain.DomainData;

namespace Treasury.Tests.Infrastructure.Persistence.Repositories;

public class LedgerTransactionRepositoryTests : DatabaseTests
{
    public LedgerTransactionRepositoryTests(PostgresServer server) : base(server) { }

    public static TheoryData<decimal?> Fx => new() { (decimal?)null, 950.5m };

    [Theory]
    [MemberData(nameof(Fx))]
    public async Task GetByOperationId_Should_ReturnTheTransactionAsItWasRecorded(decimal? fx)
    {
        var request = NewRequest();
        var record = new LedgerTransaction(
            "tx-1",
            Guid.NewGuid(),
            "ACC-USD-1",
            "ACC-CLP-1",
            MoneyOf(10.55m, "USD"),
            MoneyOf(10027m, "CLP"),
            fx,
            new DateTime(2026, 5, 28, 13, 0, 0, DateTimeKind.Utc));
        await request.UnitOfWork.Execute<Success>(async () =>
        {
            await request.Transactions.Add(record);
            return Result.Success;
        }, TestToken);

        var stored = await NewRequest().Transactions.GetByOperationId(record.OperationId);

        Assert.Equivalent(record, stored, strict: true);
    }

    [Fact]
    public async Task GetByOperationId_Should_ReturnNull_WhenNothingWasRecorded()
    {
        Assert.Null(await NewRequest().Transactions.GetByOperationId(Guid.NewGuid()));
    }
}
