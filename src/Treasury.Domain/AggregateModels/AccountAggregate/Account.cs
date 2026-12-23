using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.Models;
using Treasury.Domain.ValueObjects;

namespace Treasury.Domain.AggregateModels.AccountAggregate;

public sealed class Account : AggregateRoot<string>
{
    public Money Balance { get; private set; }
    public AccountStatus Status { get; private set; }

    public Account(string id, Money balance, AccountStatus status)
        : base(id)
    {
        Balance = balance;
        Status = status;
    }

    // TODO: active account, matching currency and sufficient funds.
    public void Debit(Money amount) => throw new NotImplementedException();

    // TODO: active account and matching currency.
    public void Credit(Money amount) => throw new NotImplementedException();
}
