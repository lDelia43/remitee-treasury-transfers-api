using ErrorOr;

namespace Treasury.Domain.Errors;

public static class DomainErrors
{
    public static readonly Error SAME_ACCOUNT = Error.Validation(
        "SAME_ACCOUNT", "The source and the target must be different accounts.");

    public static readonly Error UNSUPPORTED_CURRENCY = Error.Validation(
        "UNSUPPORTED_CURRENCY", "The currency is not supported.");

    public static readonly Error INVALID_AMOUNT = Error.Validation(
        "INVALID_AMOUNT", "The amount must be greater than zero, with no more decimals than its currency allows.");

    public static readonly Error INVALID_FX = Error.Validation(
        "INVALID_FX", "The fx must be greater than zero, and not too large to convert the amount.");

    public static readonly Error ACCOUNT_NOT_FOUND = Error.NotFound(
        "ACCOUNT_NOT_FOUND", "One of the accounts does not exist.");

    public static readonly Error OPERATION_ID_REUSED = Error.Conflict(
        "OPERATION_ID_REUSED", "The operationId was already used for a transfer with different data.");

    public static readonly Error ACCOUNT_NOT_ACTIVE = Error.Failure(
        "ACCOUNT_NOT_ACTIVE", "One of the accounts is not active.");

    public static readonly Error CURRENCY_MISMATCH = Error.Failure(
        "CURRENCY_MISMATCH", "The currency of the amount is not the currency of the account.");

    public static readonly Error FX_REQUIRED = Error.Failure(
        "FX_REQUIRED", "The fx is required when the accounts have different currencies.");

    public static readonly Error FX_NOT_ALLOWED = Error.Failure(
        "FX_NOT_ALLOWED", "The fx is not allowed when both accounts have the same currency.");

    public static readonly Error CREDIT_TOO_SMALL = Error.Failure(
        "CREDIT_TOO_SMALL", "The converted amount is less than the smallest unit of the target currency.");

    public static readonly Error INSUFFICIENT_FUNDS = Error.Failure(
        "INSUFFICIENT_FUNDS", "The source account does not have enough funds.");
}
