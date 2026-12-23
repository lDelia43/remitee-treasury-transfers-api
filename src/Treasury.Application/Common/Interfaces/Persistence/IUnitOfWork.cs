using ErrorOr;

namespace Treasury.Application.Common.Interfaces.Persistence;

public interface IUnitOfWork
{
    /// <summary>Saves every change, or none if the operation returns an error or throws.</summary>
    Task<ErrorOr<T>> Execute<T>(Func<Task<ErrorOr<T>>> operation, CancellationToken cancellationToken);
}
