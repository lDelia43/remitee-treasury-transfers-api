using Microsoft.AspNetCore.Diagnostics;

namespace Treasury.Api.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) => ValueTask.FromResult(false);
}
