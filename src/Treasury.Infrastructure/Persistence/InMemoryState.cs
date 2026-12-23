using System.Collections.Immutable;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence;

/// <summary>Everything that is stored at one moment. It never changes: each change gives a new state.</summary>
public sealed record InMemoryState(
    ImmutableDictionary<string, AccountRow> Accounts,
    ImmutableDictionary<Guid, LedgerTransaction> Transactions);
