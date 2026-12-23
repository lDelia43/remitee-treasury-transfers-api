using ErrorOr;
using MediatR;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Application.Transfers.Common.CreateTransfer;
using Treasury.Domain.Errors;
using Treasury.Domain.Services;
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
        {
            return amount.Errors;
        }

        var (source, target) = await _accountRepository.GetForTransfer(request.SourceAccountId, request.TargetAccountId);

        // After locking the accounts, so that copies sent at the same time find the transaction of the first one.
        var previous = await _ledgerTransactionRepository.GetByOperationId(request.OperationId);
        if (previous is not null)
        {
            return previous.Matches(request.SourceAccountId, request.TargetAccountId, amount.Value, request.Fx)
                ? new CreateTransferResult(previous)
                : DomainErrors.OPERATION_ID_REUSED;
        }

        if (source is null || target is null)
        {
            return DomainErrors.ACCOUNT_NOT_FOUND;
        }

        // In milliseconds, because PostgreSQL would drop the last digits and a retry would not get the same date.
        var now = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()).UtcDateTime;
        var transaction = TransferService.Execute(request.OperationId, source, target, amount.Value, request.Fx, now);
        if (transaction.IsError)
        {
            return transaction.Errors;
        }
        await _ledgerTransactionRepository.Add(transaction.Value);
        return new CreateTransferResult(transaction.Value);
    }
}
