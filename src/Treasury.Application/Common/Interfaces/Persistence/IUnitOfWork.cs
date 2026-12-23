using ErrorOr;

namespace Treasury.Application.Common.Interfaces.Persistence;

/// <summary>Runs an operation as a single atomic unit: every change is applied, or none is.</summary>
public interface IUnitOfWork
{
    /// <summary>The changes are dropped when the operation returns an error or throws.</summary>
    Task<ErrorOr<T>> Execute<T>(Func<Task<ErrorOr<T>>> operation, CancellationToken cancellationToken);
}
