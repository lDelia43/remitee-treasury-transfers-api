using Npgsql;
using Testcontainers.PostgreSql;

namespace Treasury.Tests;

public sealed class PostgresServer : IAsyncLifetime
{
    public const string COLLECTION = "PostgreSQL";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async ValueTask InitializeAsync() => await _container.StartAsync();

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    public string NewConnectionString() => new NpgsqlConnectionStringBuilder(_container.GetConnectionString())
    {
        Database = $"treasury_{Guid.NewGuid():N}",
        Pooling = false,
    }.ConnectionString;
}

[CollectionDefinition(PostgresServer.COLLECTION)]
public class PostgresCollection : ICollectionFixture<PostgresServer>;
