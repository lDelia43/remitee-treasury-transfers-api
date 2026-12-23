using ErrorOr;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Application.Transfers.Commands.CreateTransfer;
using Treasury.Application.Transfers.Common.CreateTransfer;

namespace Treasury.Tests.Api;

[Collection(PostgresServer.COLLECTION)]
public class StartupTests
{
    private readonly PostgresServer _server;

    public StartupTests(PostgresServer server)
    {
        _server = server;
    }

    [Fact]
    public void Api_Should_ResolveTheTransferHandler_WhenItStarts()
    {
        using var api = new TreasuryApi(_server);
        using var scope = api.Services.CreateScope();

        var handler = scope.ServiceProvider
            .GetService<IRequestHandler<CreateTransferCommand, ErrorOr<CreateTransferResult>>>();

        Assert.IsType<CreateTransferCommandHandler>(handler);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/health")]
    public async Task Api_Should_SayThatItIsHealthy(string url)
    {
        using var api = new TreasuryApi(_server);

        var body = await api.CreateClient().GetStringAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal("""{"status":"Healthy"}""", body);
    }
}
