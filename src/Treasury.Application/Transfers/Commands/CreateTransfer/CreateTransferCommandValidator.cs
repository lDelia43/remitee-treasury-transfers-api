using FluentValidation;
using Treasury.Domain.Errors;
using Treasury.Domain.ValueObjects;

namespace Treasury.Application.Transfers.Commands.CreateTransfer;

public class CreateTransferCommandValidator : AbstractValidator<CreateTransferCommand>
{
    public CreateTransferCommandValidator()
    {
        RuleFor(command => command.TargetAccountId)
            .NotEqual(command => command.SourceAccountId)
            .WithErrorCode(DomainErrors.SAME_ACCOUNT.Code)
            .WithMessage(DomainErrors.SAME_ACCOUNT.Description);

        RuleFor(command => command.Currency)
            .Must(code => !Currency.FromCode(code).IsError)
            .WithErrorCode(DomainErrors.UNSUPPORTED_CURRENCY.Code)
            .WithMessage(DomainErrors.UNSUPPORTED_CURRENCY.Description);

        RuleFor(command => command.Amount)
            .Must((command, amount) => amount > 0 && !Money.Create(amount, command.Currency).IsError)
            .WithErrorCode(DomainErrors.INVALID_AMOUNT.Code)
            .WithMessage(DomainErrors.INVALID_AMOUNT.Description);

        RuleFor(command => command.Fx)
            .GreaterThan(0)
            .WithErrorCode(DomainErrors.INVALID_FX.Code)
            .WithMessage(DomainErrors.INVALID_FX.Description);
    }
}
