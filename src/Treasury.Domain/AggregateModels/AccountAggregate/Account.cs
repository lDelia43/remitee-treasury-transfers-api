using ErrorOr;
using Treasury.Domain.AggregateModels.AccountAggregate.Enums;
using Treasury.Domain.Errors;
using Treasury.Domain.Models;
using Treasury.Domain.ValueObjects;

namespace Treasury.Domain.AggregateModels.AccountAggregate;

/// <summary>An internal treasury account. Its balance only changes through a debit or a credit.</summary>
public sealed class Account : AggregateRoot<string>
{
    public Money Balance { get; private set; } = null!;
    public AccountStatus Status { get; private set; }
    public bool IsActive => Status == AccountStatus.Active;

    public Account(string id, Money balance, AccountStatus status)
        : base(id)
    {
        Balance = balance;
        Status = status;
    }

    private Account() { }

    public ErrorOr<Success> Debit(Money amount) => ChangeBalance(Balance.Subtract(amount));

    public ErrorOr<Success> Credit(Money amount) => ChangeBalance(Balance.Add(amount));

    private ErrorOr<Success> ChangeBalance(ErrorOr<Money> newBalance)
    {
        if (!IsActive)
        {
            return DomainErrors.ACCOUNT_NOT_ACTIVE;
        }
        if (newBalance.IsError)
        {
            return newBalance.Errors;
        }
        Balance = newBalance.Value;
        return Result.Success;
    }
}
