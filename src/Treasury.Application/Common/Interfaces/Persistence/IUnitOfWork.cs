namespace Treasury.Application.Common.Interfaces.Persistence;

/// <summary>Runs an operation as a single atomic unit: every change is applied, or none is.</summary>
public interface IUnitOfWork
{
    Task<T> Execute<T>(Func<Task<T>> operation, CancellationToken cancellationToken);
}
