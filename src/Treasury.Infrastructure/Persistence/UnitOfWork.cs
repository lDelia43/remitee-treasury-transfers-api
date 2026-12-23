using ErrorOr;
using Treasury.Application.Common.Interfaces.Persistence;

namespace Treasury.Infrastructure.Persistence;

/// <summary>Runs an operation in a database transaction, and commits it only if the operation succeeds.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<T>> Execute<T>(Func<Task<ErrorOr<T>>> operation, CancellationToken cancellationToken)
    {
        // Otherwise, what a failed operation left in the context would be saved with this one.
        _context.ChangeTracker.Clear();

        // Leaving without a commit rolls everything back.
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var result = await operation();
        if (!result.IsError)
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        return result;
    }
}
