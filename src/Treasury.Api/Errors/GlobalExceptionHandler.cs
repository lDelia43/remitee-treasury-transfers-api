using ErrorOr;
using Microsoft.AspNetCore.Diagnostics;
using Treasury.Contracts.Common;

namespace Treasury.Api.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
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
        var (status, body) = exception switch
        {
            DomainException domainException => AnswerTo(domainException.Errors[0]),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, ApiErrors.INVALID_REQUEST),
            _ => (StatusCodes.Status500InternalServerError, ApiErrors.INTERNAL_ERROR)
        };
        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unexpected failure");
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(body, cancellationToken);
        return true;
    }

    private static (int Status, ErrorResponse Body) AnswerTo(Error error)
    {
        var body = new ErrorResponse(error.Code, error.Description);
        return error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, body),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, body),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, body),
            ErrorType.Failure => (StatusCodes.Status422UnprocessableEntity, body),
            _ => (StatusCodes.Status500InternalServerError, ApiErrors.INTERNAL_ERROR)
        };
    }
}
