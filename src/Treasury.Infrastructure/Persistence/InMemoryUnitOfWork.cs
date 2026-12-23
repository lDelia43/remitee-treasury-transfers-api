using ErrorOr;
using Treasury.Application.Common.Interfaces.Persistence;

namespace Treasury.Infrastructure.Persistence;

/// <summary>Gives each operation its own version of the state, and stores that version only if it succeeds.</summary>
public class InMemoryUnitOfWork : IUnitOfWork
{
    private readonly InMemoryStore _store;
    private InMemoryState? _draft;

    public InMemoryUnitOfWork(InMemoryStore store)
    {
        _store = store;
    }

    /// <summary>What the repositories read and change: the draft of the operation, or what is stored if none runs.</summary>
    public InMemoryState State
    {
        get => _draft ?? _store.State;
        set => _draft = _draft is null
            ? throw new InvalidOperationException("The state can only change inside a unit of work.")
            : value;
    }

    public async Task<ErrorOr<T>> Execute<T>(Func<Task<ErrorOr<T>>> operation, CancellationToken cancellationToken)
    {
        await _store.Lock.WaitAsync(cancellationToken);
        try
        {
            _draft = _store.State;
            var result = await operation();
            if (!result.IsError)
            {
                _store.State = _draft;
            }
            return result;
        }
        finally
        {
            _draft = null;
            _store.Lock.Release();
        }
    }
}
