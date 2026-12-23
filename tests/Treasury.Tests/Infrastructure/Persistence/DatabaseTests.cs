using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Infrastructure;
using Treasury.Infrastructure.Persistence;

namespace Treasury.Tests.Infrastructure.Persistence;

[Collection(PostgresServer.COLLECTION)]
public abstract class DatabaseTests : IAsyncLifetime
{
    protected ServiceProvider Services { get; }

    protected static CancellationToken TestToken => TestContext.Current.CancellationToken;

    protected DatabaseTests(PostgresServer server)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("ConnectionStrings:Default", server.CreateEmptyDatabase())])
            .Build();
        Services = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
    }

    public async ValueTask InitializeAsync() => await DbSeeder.SeedAsync(Services);

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    protected RequestServices NewRequest()
    {
        var services = Services.CreateScope().ServiceProvider;
        return new RequestServices(
            services.GetRequiredService<IUnitOfWork>(),
            services.GetRequiredService<IAccountRepository>(),
            services.GetRequiredService<ILedgerTransactionRepository>(),
            services.GetRequiredService<ApplicationDbContext>());
    }
}

public sealed record RequestServices(
    IUnitOfWork UnitOfWork,
    IAccountRepository Accounts,
    ILedgerTransactionRepository Transactions,
    ApplicationDbContext Context);
