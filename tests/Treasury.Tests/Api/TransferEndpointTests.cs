using System.Net;
using System.Net.Http.Json;
using System.Text;
using Treasury.Contracts.Common;

namespace Treasury.Tests.Api;

[Collection(PostgresServer.COLLECTION)]
public class TransferEndpointTests
{
    private readonly PostgresServer _server;

    public TransferEndpointTests(PostgresServer server)
    {
        _server = server;
    }

    [Theory]
    [InlineData("not a JSON")]
    [InlineData("""{ "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10", "sourceAccountId": "A", "targetAccountId": "B", "currency": "USD" }""")]
    [InlineData("""{ "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10", "sourceAccountId": "A", "targetAccountId": "B", "currency": "USD", "amount": "10" }""")]
    public async Task Transfer_Should_ReturnInvalidRequest_WhenTheBodyCannotBeRead(string body)
    {
        using var api = new TreasuryApi(_server);
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        var response = await api.CreateClient().PostAsync("/transfers", content, TestContext.Current.CancellationToken);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_REQUEST", error?.Code);
    }
}
