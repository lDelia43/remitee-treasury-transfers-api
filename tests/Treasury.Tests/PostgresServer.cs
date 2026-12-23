using Npgsql;
using Testcontainers.PostgreSql;

namespace Treasury.Tests;

/// <summary>A PostgreSQL that runs in Docker while the tests do. Each test uses a database of its own.</summary>
public sealed class PostgresServer : IAsyncLifetime
{
    public const string COLLECTION = "PostgreSQL";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async ValueTask InitializeAsync() => await _container.StartAsync();

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    /// <summary>For a database that does not exist yet: the first migration creates it.</summary>
    public string NewConnectionString() => new NpgsqlConnectionStringBuilder(_container.GetConnectionString())
    {
        Database = $"treasury_{Guid.NewGuid():N}",
        // No test shares its database, so a pool would only keep idle connections open.
        Pooling = false,
    }.ConnectionString;
}

[CollectionDefinition(PostgresServer.COLLECTION)]
public class PostgresCollection : ICollectionFixture<PostgresServer>;
