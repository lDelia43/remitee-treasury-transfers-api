using Treasury.Application.Common.Interfaces.Persistence;

namespace Treasury.Infrastructure.Persistence;

public class InMemoryUnitOfWork : IUnitOfWork
{
    private readonly InMemoryStore _store;

    public InMemoryUnitOfWork(InMemoryStore store)
    {
        _store = store;
    }

    // TODO: serialize concurrent operations and discard every change when the operation fails.
    public Task<T> Execute<T>(Func<Task<T>> operation, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
