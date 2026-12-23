using ErrorOr;

namespace Treasury.Domain.Errors;

/// <summary>The errors of the domain. Their codes are part of the contract in docs/API.md.</summary>
public static class DomainErrors
{
    // Validation: the request is wrong by itself.
    public static readonly Error UNSUPPORTED_CURRENCY = Error.Validation(
        "UNSUPPORTED_CURRENCY", "The currency is not supported.");

    public static readonly Error INVALID_AMOUNT = Error.Validation(
        "INVALID_AMOUNT", "The amount must be greater than zero, with no more decimals than its currency allows.");

    public static readonly Error INVALID_FX = Error.Validation(
        "INVALID_FX", "The fx must be greater than zero, and not too large to convert the amount.");

    // Failure: the request is fine, but a rule rejects it for these accounts.
    public static readonly Error CURRENCY_MISMATCH = Error.Failure(
        "CURRENCY_MISMATCH", "The currency of the amount is not the currency of the account.");

    public static readonly Error INSUFFICIENT_FUNDS = Error.Failure(
        "INSUFFICIENT_FUNDS", "The source account does not have enough funds.");
}
