using ErrorOr;
using MediatR;
using Treasury.Application.Transfers.Common.CreateTransfer;

namespace Treasury.Application.Transfers.Commands.CreateTransfer;

public record CreateTransferCommand(
    Guid OperationId,
    string SourceAccountId,
    string TargetAccountId,
    decimal Amount,
    string Currency,
    decimal? Fx
) : IRequest<ErrorOr<CreateTransferResult>>;
