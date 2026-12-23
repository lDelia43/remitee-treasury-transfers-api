using Microsoft.Extensions.DependencyInjection;
using Treasury.Application.Common.Interfaces.Persistence;
using Treasury.Infrastructure.Persistence;
using Treasury.Infrastructure.Persistence.Repositories;

namespace Treasury.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddPersistence();
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        // A single store for every request, created here so that the seed accounts are loaded at startup.
        services.AddSingleton(new InMemoryStore());

        // Within a request, the repositories write in the same unit of work that the handler runs.
        services.AddScoped<InMemoryUnitOfWork>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<InMemoryUnitOfWork>());
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ILedgerTransactionRepository, LedgerTransactionRepository>();

        return services;
    }
}
