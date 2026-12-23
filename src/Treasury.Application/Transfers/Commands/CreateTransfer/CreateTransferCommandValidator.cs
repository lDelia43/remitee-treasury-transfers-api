using FluentValidation;

namespace Treasury.Application.Transfers.Commands.CreateTransfer;

public class CreateTransferCommandValidator : AbstractValidator<CreateTransferCommand>
{
    public CreateTransferCommandValidator()
    {
        // TODO: operationId, account ids (present and different), amount, currency and fx.
    }
}
