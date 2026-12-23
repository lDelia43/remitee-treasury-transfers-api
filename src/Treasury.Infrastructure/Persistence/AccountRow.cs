using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.ValueObjects;

namespace Treasury.Infrastructure.Persistence;

/// <summary>What is stored of an account, like a row of a table. Unlike the entity, it cannot change.</summary>
public sealed record AccountRow(string Id, Money Balance, AccountStatus Status);
