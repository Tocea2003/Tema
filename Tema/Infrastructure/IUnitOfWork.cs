using System.Data;

namespace Tema.Infrastructure
{
    public interface IUnitOfWork : IDisposable
    {
        IDbTransaction Transaction { get; }
        IDbConnection Connection { get; }
        
        // Basic transaction methods
        Task BeginTransactionAsync();
        Task BeginTransactionAsync(IsolationLevel isolationLevel);
        Task CommitAsync();
        Task RollbackAsync();
        
        // Savepoint support
        Task<string> CreateSavepointAsync(string? name = null);
        Task RollbackToSavepointAsync(string savepointName);
        
        // Convenience methods
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation);
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, IsolationLevel isolationLevel);
        Task ExecuteInTransactionAsync(Func<Task> operation);
        Task<T> ExecuteWithSavepointAsync<T>(Func<Task<T>> operation, string? savepointName = null);
        
        // Utility methods
        Task<bool> TestConnectionAsync();
        Task<TimeSpan> MeasureOperationAsync(Func<Task> operation);
    }
}