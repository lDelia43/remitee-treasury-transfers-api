using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using ErrorOr;
using MediatR;
using Moq;
using Treasury.Application.Transfers.Commands.CreateTransfer;
using Treasury.Application.Transfers.Common.CreateTransfer;
using Treasury.Domain.Errors;

namespace Treasury.Tests.Api.Errors;

[Collection(PostgresServer.COLLECTION)]
public class ErrorHandlingTests
{
    private const string TRANSFER = """
        {
          "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
          "sourceAccountId": "ACC-USD-1",
          "targetAccountId": "ACC-USD-2",
          "amount": 10.00,
          "currency": "USD"
        }
        """;
    private const string INVALID_REQUEST = """
        {"code":"INVALID_REQUEST","message":"The body is not valid JSON, or a field is missing or has the wrong type."}
        """;

    private readonly PostgresServer _server;
    private readonly Mock<ISender> _sender = new(MockBehavior.Strict);

    public ErrorHandlingTests(PostgresServer server)
    {
        _server = server;
    }

    [Fact]
    public async Task Api_Should_AnswerWithTheCodeOfTheRule_WhenATransferIsRejected()
    {
        _sender.Setup(sender => sender.Send(It.IsAny<CreateTransferCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<CreateTransferResult>)DomainErrors.INSUFFICIENT_FUNDS);
        using var api = new TreasuryApi(_server, sender: _sender.Object);

        var (status, body) = await Send(api, TRANSFER);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
        Assert.Equal(
            """{"code":"INSUFFICIENT_FUNDS","message":"The source account does not have enough funds."}""", body);
        Assert.Empty(api.LoggedErrors);
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task Api_Should_KeepTheDetailsInItsLog_WhenTheFailureIsUnexpected(string environment)
    {
        var failure = new InvalidOperationException("A detail of the server.");
        _sender.Setup(sender => sender.Send(It.IsAny<CreateTransferCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(failure);
        using var api = new TreasuryApi(_server, environment, _sender.Object);

        var (status, body) = await Send(api, TRANSFER);

        Assert.Equal(HttpStatusCode.InternalServerError, status);
        Assert.Equal("""{"code":"INTERNAL_ERROR","message":"An unexpected error occurred."}""", body);
        Assert.Equal([failure], api.LoggedErrors);
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("""{ "operationId": """)]
    public async Task Api_Should_AnswerInvalidRequest_WhenTheBodyIsNotATransfer(string content)
    {
        using var api = new TreasuryApi(_server, sender: _sender.Object);

        Assert.Equal((HttpStatusCode.BadRequest, INVALID_REQUEST), await Send(api, content));
    }

    [Theory]
    [InlineData("operationId", null)]
    [InlineData("operationId", "\"not-a-uuid\"")]
    [InlineData("sourceAccountId", null)]
    [InlineData("sourceAccountId", "null")]
    [InlineData("targetAccountId", null)]
    [InlineData("amount", null)]
    [InlineData("amount", "\"10.00\"")]
    [InlineData("currency", null)]
    public async Task Api_Should_AnswerInvalidRequest_WhenAFieldIsMissingOrHasTheWrongType(string field, string? value)
    {
        var transfer = JsonNode.Parse(TRANSFER)!.AsObject();
        transfer.Remove(field);
        if (value is not null)
        {
            transfer[field] = JsonNode.Parse(value);
        }
        using var api = new TreasuryApi(_server, sender: _sender.Object);

        Assert.Equal((HttpStatusCode.BadRequest, INVALID_REQUEST), await Send(api, transfer.ToJsonString()));
    }

    [Theory]
    [InlineData("POST", "/transfer", "application/json", HttpStatusCode.NotFound, "NOT_FOUND")]
    [InlineData("PUT", "/transfers", "application/json", HttpStatusCode.MethodNotAllowed, "METHOD_NOT_ALLOWED")]
    [InlineData("POST", "/transfers", "text/plain", HttpStatusCode.UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE")]
    public async Task Api_Should_NameTheErrorAfterItsStatus_WhenAspNetRejectsTheRequest(
        string method, string url, string contentType, HttpStatusCode expected, string code)
    {
        using var api = new TreasuryApi(_server, sender: _sender.Object);

        var (status, body) = await Send(api, TRANSFER, method, url, contentType);

        Assert.Equal(expected, status);
        Assert.Equal(["code", "message"], JsonNode.Parse(body)!.AsObject().Select(field => field.Key));
        Assert.Equal(code, JsonNode.Parse(body)!["code"]!.GetValue<string>());
    }

    private static async Task<(HttpStatusCode Status, string Body)> Send(
        TreasuryApi api,
        string content,
        string method = "POST",
        string url = "/transfers",
        string contentType = "application/json")
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url)
        {
            Content = new StringContent(content, Encoding.UTF8, contentType)
        };
        using var response = await api.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);
        return (response.StatusCode, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
