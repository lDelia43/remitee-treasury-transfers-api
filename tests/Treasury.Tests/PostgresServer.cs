using Npgsql;
using Testcontainers.PostgreSql;

namespace Treasury.Tests;

public sealed class PostgresServer : IAsyncLifetime
{
    public const string COLLECTION = "PostgreSQL";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async ValueTask InitializeAsync() => await _container.StartAsync();

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    public string CreateEmptyDatabase()
    {
        var name = $"treasury_{Guid.NewGuid():N}";
        using var connection = new NpgsqlConnection(_container.GetConnectionString());
        connection.Open();
        using var command = new NpgsqlCommand($"CREATE DATABASE {name}", connection);
        command.ExecuteNonQuery();

        return new NpgsqlConnectionStringBuilder(_container.GetConnectionString())
        {
            Database = name,
            Pooling = false,
        }.ConnectionString;
    }
}

[CollectionDefinition(PostgresServer.COLLECTION)]
public class PostgresCollection : ICollectionFixture<PostgresServer>;
