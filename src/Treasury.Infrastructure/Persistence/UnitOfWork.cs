using ErrorOr;
using Treasury.Application.Common.Interfaces.Persistence;

namespace Treasury.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<T>> Execute<T>(Func<Task<ErrorOr<T>>> operation, CancellationToken cancellationToken)
    {
        // So that what a failed operation left behind is not saved with this one.
        _context.ChangeTracker.Clear();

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
