using ErrorOr;
using MediatR;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Application.Transfers.Common.CreateTransfer;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;
using Treasury.Domain.Errors;
using Treasury.Domain.ValueObjects;

namespace Treasury.Application.Transfers.Commands.CreateTransfer;

public class CreateTransferCommandHandler : IRequestHandler<CreateTransferCommand, ErrorOr<CreateTransferResult>>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerTransactionRepository _ledgerTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTransferCommandHandler(
        IAccountRepository accountRepository,
        ILedgerTransactionRepository ledgerTransactionRepository,
        IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _ledgerTransactionRepository = ledgerTransactionRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<ErrorOr<CreateTransferResult>> Handle(CreateTransferCommand request, CancellationToken cancellationToken) =>
        _unitOfWork.Execute(() => Transfer(request), cancellationToken);

    private async Task<ErrorOr<CreateTransferResult>> Transfer(CreateTransferCommand request)
    {
        var amount = Money.Create(request.Amount, request.Currency);
        if (amount.IsError)
            return amount.Errors;

        var accounts = await _accountRepository.GetForTransfer(request.SourceAccountId, request.TargetAccountId);

        // After locking the accounts, so that copies sent at the same time find the transaction of the first one.
        var previous = await _ledgerTransactionRepository.GetByOperationId(request.OperationId);
        if (previous is not null)
        {
            return previous.Matches(request.SourceAccountId, request.TargetAccountId, amount.Value, request.Fx)
                ? new CreateTransferResult(previous)
                : DomainErrors.OPERATION_ID_REUSED;
        }

        if (accounts.Source is null || accounts.Target is null)
            return DomainErrors.ACCOUNT_NOT_FOUND;

        var transaction = MoveFunds(request, accounts.Source, accounts.Target, amount.Value);
        if (transaction.IsError)
            return transaction.Errors;

        await _ledgerTransactionRepository.Add(transaction.Value);
        return new CreateTransferResult(transaction.Value);
    }

    private static ErrorOr<LedgerTransaction> MoveFunds(
        CreateTransferCommand request,
        Account source,
        Account target,
        Money amount)
    {
        if (!source.IsActive || !target.IsActive)
            return DomainErrors.ACCOUNT_NOT_ACTIVE;

        if (amount.Currency != source.Balance.Currency)
            return DomainErrors.CURRENCY_MISMATCH;

        var credited = GetAmountToCredit(amount, target.Balance.Currency, request.Fx);
        if (credited.IsError)
            return credited.Errors;

        if (credited.Value.Amount == 0)
            return DomainErrors.CREDIT_TOO_SMALL;

        var debit = source.Debit(amount);
        if (debit.IsError)
            return debit.Errors;

        var credit = target.Credit(credited.Value);
        if (credit.IsError)
            return credit.Errors;

        return new LedgerTransaction(
            $"tx-{Guid.NewGuid()}",
            request.OperationId,
            source.Id,
            target.Id,
            amount,
            credited.Value,
            request.Fx,
            NowInMilliseconds());
    }

    private static ErrorOr<Money> GetAmountToCredit(Money amount, Currency target, decimal? fx)
    {
        var sameCurrency = amount.Currency == target;
        if (sameCurrency && fx is not null)
            return DomainErrors.FX_NOT_ALLOWED;

        if (sameCurrency)
            return amount;

        if (fx is null)
            return DomainErrors.FX_REQUIRED;

        return amount.ConvertTo(target, fx.Value);
    }

    // PostgreSQL would drop the last digits, and a retry would not get the same date.
    private static DateTime NowInMilliseconds() =>
        DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()).UtcDateTime;
}
