using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Contracts.Common;
using Treasury.Contracts.Transfers.CreateTransfer;
using Treasury.Infrastructure.Persistence;

namespace Treasury.Tests.Api;

[Collection(PostgresServer.COLLECTION)]
public sealed class TransferEndpointTests : IDisposable
{
    private static readonly CreateTransferRequest TRANSFER = new(Guid.NewGuid(), "ACC-USD-1", "ACC-USD-2", 100.00m, "USD");

    private readonly TreasuryApi _api;
    private readonly HttpClient _client;

    public TransferEndpointTests(PostgresServer server)
    {
        _api = new TreasuryApi(server);
        _client = _api.CreateClient();
    }

    public static TheoryData<CreateTransferRequest, decimal, decimal> Transfers => new()
    {
        { TRANSFER, 100.00m, 600.00m },
        { TRANSFER with { TargetAccountId = "ACC-ARS-1", Fx = 1000m }, 100000.00m, 1100000.00m },
        { TRANSFER with { TargetAccountId = "ACC-CLP-1", Amount = 10.55m, Fx = 950.5m }, 10027m, 10027m },
    };

    public static TheoryData<CreateTransferRequest, HttpStatusCode, string> Rejections => new()
    {
        { TRANSFER with { TargetAccountId = "ACC-USD-1" }, HttpStatusCode.BadRequest, "SAME_ACCOUNT" },
        { TRANSFER with { Currency = "EUR" }, HttpStatusCode.BadRequest, "UNSUPPORTED_CURRENCY" },
        { TRANSFER with { Amount = 0m }, HttpStatusCode.BadRequest, "INVALID_AMOUNT" },
        { TRANSFER with { Amount = 10.555m }, HttpStatusCode.BadRequest, "INVALID_AMOUNT" },
        { TRANSFER with { TargetAccountId = "ACC-ARS-1", Fx = 0m }, HttpStatusCode.BadRequest, "INVALID_FX" },
        { TRANSFER with { TargetAccountId = "ACC-NONE" }, HttpStatusCode.NotFound, "ACCOUNT_NOT_FOUND" },
        { TRANSFER with { TargetAccountId = "ACC-FROZEN" }, HttpStatusCode.UnprocessableEntity, "ACCOUNT_NOT_ACTIVE" },
        { TRANSFER with { Currency = "ARS" }, HttpStatusCode.UnprocessableEntity, "CURRENCY_MISMATCH" },
        { TRANSFER with { TargetAccountId = "ACC-ARS-1" }, HttpStatusCode.UnprocessableEntity, "FX_REQUIRED" },
        { TRANSFER with { Fx = 1m }, HttpStatusCode.UnprocessableEntity, "FX_NOT_ALLOWED" },
        { TRANSFER with { Amount = 10000.01m }, HttpStatusCode.UnprocessableEntity, "INSUFFICIENT_FUNDS" },
    };

    [Theory]
    [MemberData(nameof(Transfers))]
    public async Task Transfer_Should_MoveTheFunds(CreateTransferRequest request, decimal credited, decimal targetBalance)
    {
        var response = await Send(request);
        var body = await response.Content.ReadFromJsonAsync<CreateTransferResponse>(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("COMPLETED", request.Amount, credited), (body!.Status, body.AmountDebited, body.AmountCredited));
        Assert.Equal(10000.00m - request.Amount, await BalanceOf(request.SourceAccountId));
        Assert.Equal(targetBalance, await BalanceOf(request.TargetAccountId));
    }

    [Theory]
    [MemberData(nameof(Rejections))]
    public async Task Transfer_Should_MoveNothing_WhenItIsRejected(CreateTransferRequest request, HttpStatusCode status, string code)
    {
        var response = await Send(request);

        Assert.Equal((status, code), (response.StatusCode, await CodeOf(response)));
        Assert.Equal(10000.00m, await BalanceOf("ACC-USD-1"));
    }

    [Fact]
    public async Task Transfer_Should_MoveTheFundsOnce_WhenItIsSentManyTimesAtOnce()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Send(TRANSFER)));
        var bodies = await Task.WhenAll(responses.Select(
            response => response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
        Assert.Single(bodies.Distinct());
        Assert.Equal(9900.00m, await BalanceOf("ACC-USD-1"));
    }

    [Fact]
    public async Task Transfer_Should_ReturnConflict_WhenTheOperationIdHasOtherData()
    {
        await Send(TRANSFER);

        var response = await Send(TRANSFER with { Amount = 50.00m });

        Assert.Equal((HttpStatusCode.Conflict, "OPERATION_ID_REUSED"), (response.StatusCode, await CodeOf(response)));
        Assert.Equal(9900.00m, await BalanceOf("ACC-USD-1"));
    }

    [Fact]
    public async Task Transfer_Should_AcceptTheSameOperationId_WhenTheFirstOneWasRejected()
    {
        await Send(TRANSFER with { Amount = 10000.01m });

        var response = await Send(TRANSFER);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData("not a JSON")]
    [InlineData("""{ "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10", "sourceAccountId": "A", "targetAccountId": "B", "currency": "USD" }""")]
    [InlineData("""{ "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10", "sourceAccountId": "A", "targetAccountId": "B", "currency": "USD", "amount": "10" }""")]
    public async Task Transfer_Should_ReturnInvalidRequest_WhenTheBodyCannotBeRead(string body)
    {
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/transfers", content, TestContext.Current.CancellationToken);

        Assert.Equal((HttpStatusCode.BadRequest, "INVALID_REQUEST"), (response.StatusCode, await CodeOf(response)));
    }

    public void Dispose() => _api.Dispose();

    private Task<HttpResponseMessage> Send(CreateTransferRequest request) =>
        _client.PostAsJsonAsync("/transfers", request, TestContext.Current.CancellationToken);

    private static async Task<string?> CodeOf(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ErrorResponse>(TestContext.Current.CancellationToken))?.Code;

    private async Task<decimal> BalanceOf(string accountId)
    {
        using var scope = _api.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var account = await context.Accounts.SingleAsync(a => a.Id == accountId, TestContext.Current.CancellationToken);
        return account.Balance.Amount;
    }
}
