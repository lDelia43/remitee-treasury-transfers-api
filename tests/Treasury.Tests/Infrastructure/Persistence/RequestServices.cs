using Microsoft.Extensions.DependencyInjection;
using Treasury.Application.Common.Interfaces.Persistence;

namespace Treasury.Tests.Infrastructure.Persistence;

/// <summary>What the container gives to one request. Two requests share the store and nothing else.</summary>
internal sealed record RequestServices(
    IUnitOfWork UnitOfWork,
    IAccountRepository Accounts,
    ILedgerTransactionRepository Transactions)
{
    public static RequestServices From(IServiceProvider container)
    {
        var services = container.CreateScope().ServiceProvider;
        return new RequestServices(
            services.GetRequiredService<IUnitOfWork>(),
            services.GetRequiredService<IAccountRepository>(),
            services.GetRequiredService<ILedgerTransactionRepository>());
    }
}
