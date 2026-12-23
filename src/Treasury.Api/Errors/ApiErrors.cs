using Treasury.Contracts.Common;

namespace Treasury.Api.Errors;

public static class ApiErrors
{
    public static readonly ErrorResponse INVALID_REQUEST = new(
        "INVALID_REQUEST", "The body is not valid JSON, or a field is missing or has the wrong type.");

    public static readonly ErrorResponse INTERNAL_ERROR = new(
        "INTERNAL_ERROR", "An unexpected error occurred.");
}
