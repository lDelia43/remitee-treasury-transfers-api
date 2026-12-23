using System.Text.Json;
using ErrorOr;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Treasury.Api.Errors;
using Treasury.Contracts.Common;
using Treasury.Domain.Errors;

namespace Treasury.Tests.Api.Errors;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<ILogger<GlobalExceptionHandler>> _logger = new();

    public static TheoryData<Error, int> Rejections => new()
    {
        { DomainErrors.SAME_ACCOUNT, 400 },
        { Error.NotFound("ACCOUNT_NOT_FOUND"), 404 },
        { Error.Conflict("OPERATION_ID_REUSED"), 409 },
        { DomainErrors.INSUFFICIENT_FUNDS, 422 },
    };

    [Theory]
    [MemberData(nameof(Rejections))]
    public async Task TryHandleAsync_Should_AnswerWithTheStatusOfTheError_WhenATransferIsRejected(Error error, int status)
    {
        var answer = await Handle(new DomainException([error]));

        Assert.Equal((status, new ErrorResponse(error.Code, error.Description)), answer);
    }

    [Fact]
    public async Task TryHandleAsync_Should_LeaveTheDetailsInTheLog_WhenTheFailureIsUnexpected()
    {
        var failure = new InvalidOperationException("A detail of the server.");

        var answer = await Handle(failure);

        Assert.Equal((500, new ErrorResponse("INTERNAL_ERROR", "An unexpected error occurred.")), answer);
        _logger.Verify(logger => logger.Log(
            LogLevel.Error, It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), failure, It.IsAny<Func<It.IsAnyType, Exception?, string>>()));
    }

    private async Task<(int, ErrorResponse?)> Handle(Exception exception)
    {
        using var body = new MemoryStream();
        var context = new DefaultHttpContext { Response = { Body = body } };

        await new GlobalExceptionHandler(_logger.Object)
            .TryHandleAsync(context, exception, TestContext.Current.CancellationToken);

        return (context.Response.StatusCode, JsonSerializer.Deserialize<ErrorResponse>(body.ToArray(), JsonSerializerOptions.Web));
    }
}
