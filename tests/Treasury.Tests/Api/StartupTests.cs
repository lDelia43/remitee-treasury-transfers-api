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
        // In Development the container also checks every registration when it is built.
        using var api = new TreasuryApi(_server);
        using var scope = api.Services.CreateScope();

        var handler = scope.ServiceProvider
            .GetService<IRequestHandler<CreateTransferCommand, ErrorOr<CreateTransferResult>>>();

        Assert.IsType<CreateTransferCommandHandler>(handler);
    }
}
