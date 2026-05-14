using System.Data;

namespace JAGPROSync.Infrastructure.Data
{
    public interface IDbExecutor
    {
        Task<TResult> WithConnectionAsync<TResult>(
            Func<IDbConnection, Task<TResult>> action,
            CancellationToken ct = default);

        Task WithConnectionAsync(
            Func<IDbConnection, Task> action,
            CancellationToken ct = default);

        Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default);

        Task<T?> QuerySingleOrDefaultAsync<T>(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default);

        Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default);
    }
}