using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Application.Transfers.Commands.CreateTransfer;
using Treasury.Application.Transfers.Common.CreateTransfer;

namespace Treasury.Tests.Api;

public class StartupTests
{
    [Fact]
    public void Api_Should_ResolveTheTransferHandler_WhenItStarts()
    {
        // In Development the container also checks every registration when it is built.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var scope = factory.Services.CreateScope();

        var handler = scope.ServiceProvider
            .GetService<IRequestHandler<CreateTransferCommand, ErrorOr<CreateTransferResult>>>();

        Assert.IsType<CreateTransferCommandHandler>(handler);
    }
}
