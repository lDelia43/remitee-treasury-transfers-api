using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Tests.Domain.AggregateModels.LedgerTransactionAggregate;

public class LedgerTransactionTests
{
    [Fact]
    public void Properties_Should_NotBeWritable_SoThatARecordNeverChanges()
    {
        Assert.DoesNotContain(
            typeof(LedgerTransaction).GetProperties(),
            property => property.SetMethod is { IsPublic: true });
    }
}
