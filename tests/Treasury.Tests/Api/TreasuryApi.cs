using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Treasury.Tests.Api;

internal sealed class TreasuryApi : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _environment;

    public TreasuryApi(PostgresServer server, string environment = "Development")
    {
        _connectionString = server.NewConnectionString();
        _environment = environment;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
    }
}
