using Microsoft.AspNetCore.Diagnostics;

namespace Treasury.Api.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
    // TODO: map DomainException to its HTTP status with a { code, message } body (ErrorResponse).
    //       Returning false lets the default handler answer with a 500.
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) => ValueTask.FromResult(false);
}
