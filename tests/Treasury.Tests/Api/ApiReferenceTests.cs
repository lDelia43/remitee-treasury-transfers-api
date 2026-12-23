using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Treasury.Tests.Api;

public class ApiReferenceTests
{
    private const string DOCUMENT_URL = "/openapi/v1.json";
    private const string SCALAR_URL = "/scalar";

    [Theory]
    [InlineData(DOCUMENT_URL)]
    [InlineData(SCALAR_URL)]
    public async Task Reference_Should_BeServed_InDevelopment(string url)
    {
        using var factory = CreateApi("Development");

        var response = await factory.CreateClient().GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(DOCUMENT_URL)]
    [InlineData(SCALAR_URL)]
    public async Task Reference_Should_NotBeServed_InProduction(string url)
    {
        using var factory = CreateApi("Production");

        var response = await factory.CreateClient().GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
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
    public async Task Api_Should_RejectAnAmountSentAsText()
    {
        const string BODY = """
            {
              "operationId": "a3f1c9d2-5b7e-4c1a-9f0d-2e8b6a4c7d10",
              "sourceAccountId": "ACC-USD-1",
              "targetAccountId": "ACC-USD-2",
              "amount": "100.00",
              "currency": "USD"
            }
            """;
        using var factory = CreateApi("Development");
        using var content = new StringContent(BODY, Encoding.UTF8, "application/json");

        var response = await factory.CreateClient()
            .PostAsync("/transfers", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateApi(string environment) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment(environment));

    private static async Task<JsonElement> GetRequestSchema()
    {
        using var factory = CreateApi("Development");
        var json = await factory.CreateClient().GetStringAsync(DOCUMENT_URL, TestContext.Current.CancellationToken);

        return JsonDocument.Parse(json).RootElement
            .GetProperty("components").GetProperty("schemas").GetProperty("CreateTransferRequest");
    }
}
