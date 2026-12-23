using System.Collections.Immutable;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence;

/// <summary>Plays the role of the database while the API runs. Only the unit of work uses it.</summary>
public class InMemoryStore
{
    /// <summary>Lets one operation in at a time. It is here because every request shares this object.</summary>
    public SemaphoreSlim Lock { get; } = new(1, 1);

    public InMemoryState State { get; set; } = new(
        SeedAccounts.Create().ToImmutableDictionary(account => account.Id),
        ImmutableDictionary<Guid, LedgerTransaction>.Empty);
}
