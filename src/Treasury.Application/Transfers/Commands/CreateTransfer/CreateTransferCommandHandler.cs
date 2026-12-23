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

    public Task<ErrorOr<CreateTransferResult>> Handle(CreateTransferCommand request, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
