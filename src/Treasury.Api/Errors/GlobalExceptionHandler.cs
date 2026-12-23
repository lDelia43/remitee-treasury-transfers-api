using ErrorOr;
using Microsoft.AspNetCore.Diagnostics;
using Treasury.Contracts.Common;

namespace Treasury.Api.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
    private static readonly Error INTERNAL_ERROR = Error.Unexpected("INTERNAL_ERROR", "An unexpected error occurred.");

    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = INTERNAL_ERROR;
        if (exception is DomainException domainException)
        {
            error = domainException.Errors[0];
        }
        else
        {
            _logger.LogError(exception, "Unexpected failure");
        }

        httpContext.Response.StatusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Failure => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponse(error.Code, error.Description), cancellationToken);
        return true;
    }
}
