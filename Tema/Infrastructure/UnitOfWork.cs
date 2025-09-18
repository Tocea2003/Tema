using Microsoft.Data.SqlClient;
using System.Data;

namespace Tema.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly string _connectionString;
        private IDbConnection? _connection;
        private IDbTransaction? _transaction;
        private bool _disposed;
        private readonly Stack<string> _savepoints = new();
        private readonly ILogger<UnitOfWork> _logger;

        public UnitOfWork(IConfiguration configuration, ILogger<UnitOfWork> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
            _logger = logger;
        }

        public IDbConnection Connection
        {
            get
            {
                if (_connection == null)
                {
                    _connection = new SqlConnection(_connectionString);
                    _connection.Open();
                    _logger.LogDebug("Database connection opened");
                }
                return _connection;
            }
        }

        public IDbTransaction Transaction => _transaction 
            ?? throw new InvalidOperationException("Transaction not started. Call BeginTransactionAsync first.");

        public async Task BeginTransactionAsync()
        {
            await BeginTransactionAsync(IsolationLevel.ReadCommitted);
        }

        public async Task BeginTransactionAsync(IsolationLevel isolationLevel)
        {
            if (_transaction != null)
                throw new InvalidOperationException("Transaction already started");

            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
                await ((SqlConnection)_connection).OpenAsync();
                _logger.LogDebug("Database connection opened for transaction");
            }
            else if (_connection.State != ConnectionState.Open)
            {
                await ((SqlConnection)_connection).OpenAsync();
            }

            _transaction = _connection.BeginTransaction(isolationLevel);
            _logger.LogInformation("Transaction started with isolation level: {IsolationLevel}", isolationLevel);
        }

        public async Task CommitAsync()
        {
            if (_transaction == null)
                throw new InvalidOperationException("No transaction to commit");

            try
            {
                _transaction.Commit();
                _logger.LogInformation("Transaction committed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to commit transaction, attempting rollback");
                await RollbackAsync();
                throw;
            }
            finally
            {
                _transaction.Dispose();
                _transaction = null;
                _savepoints.Clear();
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction == null)
                return;

            try
            {
                _transaction.Rollback();
                _logger.LogWarning("Transaction rolled back");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to rollback transaction");
            }
            finally
            {
                _transaction.Dispose();
                _transaction = null;
                _savepoints.Clear();
            }
        }

        public async Task<string> CreateSavepointAsync(string? name = null)
        {
            if (_transaction == null)
                throw new InvalidOperationException("No active transaction for savepoint");

            var savepointName = name ?? $"SP_{Guid.NewGuid():N}";
            
            try
            {
                var command = _connection!.CreateCommand();
                command.Transaction = _transaction;
                command.CommandText = $"SAVE TRANSACTION {savepointName}";
                await ((SqlCommand)command).ExecuteNonQueryAsync();
                
                _savepoints.Push(savepointName);
                _logger.LogDebug("Savepoint created: {SavepointName}", savepointName);
                
                return savepointName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create savepoint: {SavepointName}", savepointName);
                throw;
            }
        }

        public async Task RollbackToSavepointAsync(string savepointName)
        {
            if (_transaction == null)
                throw new InvalidOperationException("No active transaction for savepoint rollback");

            try
            {
                var command = _connection!.CreateCommand();
                command.Transaction = _transaction;
                command.CommandText = $"ROLLBACK TRANSACTION {savepointName}";
                await ((SqlCommand)command).ExecuteNonQueryAsync();
                
                // Remove savepoints created after this one
                while (_savepoints.Count > 0 && _savepoints.Peek() != savepointName)
                {
                    _savepoints.Pop();
                }
                
                _logger.LogInformation("Rolled back to savepoint: {SavepointName}", savepointName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to rollback to savepoint: {SavepointName}", savepointName);
                throw;
            }
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            await BeginTransactionAsync();
            try
            {
                var result = await operation();
                await CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed in transaction, rolling back");
                await RollbackAsync();
                throw;
            }
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, IsolationLevel isolationLevel)
        {
            await BeginTransactionAsync(isolationLevel);
            try
            {
                var result = await operation();
                await CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed in transaction with isolation {IsolationLevel}, rolling back", isolationLevel);
                await RollbackAsync();
                throw;
            }
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            await BeginTransactionAsync();
            try
            {
                await operation();
                await CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Operation failed in transaction, rolling back");
                await RollbackAsync();
                throw;
            }
        }

        public async Task<T> ExecuteWithSavepointAsync<T>(Func<Task<T>> operation, string? savepointName = null)
        {
            if (_transaction == null)
                throw new InvalidOperationException("No active transaction for savepoint operation");

            var savepoint = await CreateSavepointAsync(savepointName);
            try
            {
                var result = await operation();
                _logger.LogDebug("Operation completed successfully with savepoint: {SavepointName}", savepoint);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Operation failed, rolling back to savepoint: {SavepointName}", savepoint);
                await RollbackToSavepointAsync(savepoint);
                throw;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var testConnection = new SqlConnection(_connectionString);
                await testConnection.OpenAsync();
                
                using var command = testConnection.CreateCommand();
                command.CommandText = "SELECT 1";
                await command.ExecuteScalarAsync();
                
                _logger.LogDebug("Connection test successful");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Connection test failed");
                return false;
            }
        }

        public async Task<TimeSpan> MeasureOperationAsync(Func<Task> operation)
        {
            var startTime = DateTime.UtcNow;
            await operation();
            var endTime = DateTime.UtcNow;
            var duration = endTime - startTime;
            
            _logger.LogDebug("Operation completed in {Duration}ms", duration.TotalMilliseconds);
            return duration;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                _transaction?.Dispose();
                _connection?.Dispose();
                _logger.LogDebug("UnitOfWork disposed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing UnitOfWork");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}