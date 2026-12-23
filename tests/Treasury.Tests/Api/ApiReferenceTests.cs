using System.Net;
using System.Text.Json;
using Treasury.Api.Configuration;

namespace Treasury.Tests.Api;

[Collection(PostgresServer.COLLECTION)]
public class ApiReferenceTests
{
    private const string DOCUMENT_URL = "/openapi/v1.json";
    private const string SCALAR_URL = "/scalar";

    private readonly PostgresServer _server;

    public ApiReferenceTests(PostgresServer server)
    {
        _server = server;
    }

    [Theory]
    [InlineData(DOCUMENT_URL)]
    [InlineData(SCALAR_URL)]
    public async Task Reference_Should_BeServed_InDevelopment(string url)
    {
        using var api = new TreasuryApi(_server);

        var response = await api.CreateClient().GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(DOCUMENT_URL)]
    [InlineData(SCALAR_URL)]
    public async Task Reference_Should_NotBeServed_InProduction(string url)
    {
        using var api = new TreasuryApi(_server, "Production");

        var response = await api.CreateClient().GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Document_Should_ExplainTheApiAndTheTransfer()
    {
        var document = await GetDocument();
        var transfer = document.GetProperty("paths").GetProperty("/transfers").GetProperty("post");

        Assert.Equal(ApiDescriptions.INTRODUCTION, document.GetProperty("info").GetProperty("description").GetString());
        Assert.Equal(ApiDescriptions.CREATE_TRANSFER, transfer.GetProperty("description").GetString());
    }

    [Fact]
    public async Task Document_Should_DescribeAmountsAsDecimalNumbers()
    {
        var amount = (await GetRequestSchema()).GetProperty("properties").GetProperty("amount");

        Assert.Equal("number", amount.GetProperty("type").GetString());
        Assert.Equal("decimal", amount.GetProperty("format").GetString());
    }

    [Fact]
    public async Task Document_Should_OnlyLeaveFxOptional()
    {
        var schema = await GetRequestSchema();
        var fields = schema.GetProperty("properties").EnumerateObject().Select(field => field.Name);
        var required = schema.GetProperty("required").EnumerateArray().Select(field => field.GetString()!);

        Assert.Equal(["fx"], fields.Except(required));
    }

    [Fact]
    public async Task Document_Should_DeclareEveryStatusOfATransfer()
    {
        var responses = (await GetDocument())
            .GetProperty("paths").GetProperty("/transfers").GetProperty("post").GetProperty("responses");

        Assert.Equal(["201", "400", "404", "409", "422", "500"], responses.EnumerateObject().Select(response => response.Name));
    }

    private async Task<JsonElement> GetRequestSchema() => (await GetDocument())
        .GetProperty("components").GetProperty("schemas").GetProperty("CreateTransferRequest");

    private async Task<JsonElement> GetDocument()
    {
        using var api = new TreasuryApi(_server);
        var json = await api.CreateClient().GetStringAsync(DOCUMENT_URL, TestContext.Current.CancellationToken);

        return JsonDocument.Parse(json).RootElement;
    }
}
