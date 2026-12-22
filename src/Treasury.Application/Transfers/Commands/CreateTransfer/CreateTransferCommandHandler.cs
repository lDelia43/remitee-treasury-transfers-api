using ErrorOr;
using MediatR;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Application.Transfers.Common.CreateTransfer;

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

    // TODO, all inside the unit of work:
    //   1. Return the existing transaction when the operationId was already processed.
    //   2. Load both accounts.
    //   3. Convert the amount when the currencies differ.
    //   4. Debit the source, credit the target and record the LedgerTransaction.
    public Task<ErrorOr<CreateTransferResult>> Handle(CreateTransferCommand request, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
