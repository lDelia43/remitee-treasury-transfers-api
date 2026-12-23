using System.Text.Json;
using ErrorOr;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Treasury.Api.Errors;
using Treasury.Domain.Errors;

namespace Treasury.Tests.Api.Errors;

public class GlobalExceptionHandlerTests
{
    private readonly GlobalExceptionHandler _handler = new(NullLogger<GlobalExceptionHandler>.Instance);

    public static TheoryData<Error, int> Rejections => new()
    {
        { DomainErrors.SAME_ACCOUNT, 400 },
        { DomainErrors.UNSUPPORTED_CURRENCY, 400 },
        { DomainErrors.INVALID_AMOUNT, 400 },
        { DomainErrors.INVALID_FX, 400 },
        { Error.NotFound("ACCOUNT_NOT_FOUND", "One of the accounts does not exist."), 404 },
        { Error.Conflict("OPERATION_ID_REUSED", "The operationId was already used."), 409 },
        { DomainErrors.ACCOUNT_NOT_ACTIVE, 422 },
        { DomainErrors.CURRENCY_MISMATCH, 422 },
        { DomainErrors.FX_REQUIRED, 422 },
        { DomainErrors.FX_NOT_ALLOWED, 422 },
        { DomainErrors.CREDIT_TOO_SMALL, 422 },
        { DomainErrors.INSUFFICIENT_FUNDS, 422 },
    };

    [Theory]
    [MemberData(nameof(Rejections))]
    public async Task TryHandleAsync_Should_AnswerWithTheStatusOfTheContract_WhenATransferIsRejected(Error error, int status)
    {
        Assert.Equal((status, error.Code, error.Description), await Handle(new DomainException([error])));
    }

    [Fact]
    public async Task TryHandleAsync_Should_AnswerWithTheFirstError_WhenThereAreSeveral()
    {
        var exception = new DomainException([DomainErrors.SAME_ACCOUNT, DomainErrors.INSUFFICIENT_FUNDS]);

        var (status, code, _) = await Handle(exception);

        Assert.Equal((400, "SAME_ACCOUNT"), (status, code));
    }

    [Fact]
    public async Task TryHandleAsync_Should_AnswerInvalidRequest_WhenTheBodyIsTooLarge()
    {
        var (status, code, _) = await Handle(new BadHttpRequestException("Request body too large.", 413));

        Assert.Equal((400, "INVALID_REQUEST"), (status, code));
    }

    [Fact]
    public async Task TryHandleAsync_Should_HideTheDetails_WhenTheErrorIsNotInTheContract()
    {
        var exception = new DomainException([Error.Unexpected("SECRET", "A detail of the server.")]);

        Assert.Equal((500, "INTERNAL_ERROR", "An unexpected error occurred."), await Handle(exception));
    }

    private async Task<(int Status, string? Code, string? Message)> Handle(Exception exception)
    {
        using var body = new MemoryStream();
        var context = new DefaultHttpContext { Response = { Body = body } };

        Assert.True(await _handler.TryHandleAsync(context, exception, TestContext.Current.CancellationToken));

        var error = JsonDocument.Parse(body.ToArray()).RootElement;
        return (context.Response.StatusCode, error.GetProperty("code").GetString(), error.GetProperty("message").GetString());
    }
}
