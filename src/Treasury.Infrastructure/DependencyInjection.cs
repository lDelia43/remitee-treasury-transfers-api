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
        // Singleton: the store plays the role of the database and must outlive each request.
        services.AddSingleton<InMemoryStore>();

        services.AddScoped<IUnitOfWork, InMemoryUnitOfWork>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ILedgerTransactionRepository, LedgerTransactionRepository>();

        return services;
    }
}
