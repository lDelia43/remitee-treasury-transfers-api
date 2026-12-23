using System.Collections.Concurrent;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Treasury.Tests.Api;

internal sealed class TreasuryApi : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _environment;
    private readonly ISender? _sender;
    private readonly ErrorLog _log = new();

    public IReadOnlyCollection<Exception?> LoggedErrors => _log.Errors;

    public TreasuryApi(PostgresServer server, string environment = "Development", ISender? sender = null)
    {
        _connectionString = server.CreateEmptyDatabase();
        _environment = environment;
        _sender = sender;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.ConfigureLogging(logging => logging.AddProvider(_log));
        if (_sender is not null)
        {
            builder.ConfigureTestServices(services => services.AddSingleton(_sender));
        }
    }

    private sealed class ErrorLog : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<Exception?> Errors { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                Errors.Enqueue(exception);
            }
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public void Dispose() { }
    }
}
