using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JAGPROSync.Infrastructure.Data
{
    public class DapperDbExecutor : IDbExecutor
    {
        private readonly string _connectionString;

        public DapperDbExecutor(string connectionString)
        {
            _connectionString = connectionString;
        }

        private async Task<SqlConnection> CreateConnectionAsync(CancellationToken ct)
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);
            return connection;
        }

        public async Task<TResult> WithConnectionAsync<TResult>(
            Func<IDbConnection, Task<TResult>> action,
            CancellationToken ct = default)
        {
            await using var connection = await CreateConnectionAsync(ct);
            return await action(connection);
        }

        public async Task WithConnectionAsync(
            Func<IDbConnection, Task> action,
            CancellationToken ct = default)
        {
            await using var connection = await CreateConnectionAsync(ct);
            await action(connection);
        }

        public Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default)
        {
            return WithConnectionAsync(conn =>
                conn.QueryAsync<T>(sql, param, commandType: commandType), ct);
        }

        public Task<T?> QuerySingleOrDefaultAsync<T>(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default)
        {
            return WithConnectionAsync(conn =>
                conn.QuerySingleOrDefaultAsync<T>(sql, param, commandType: commandType), ct);
        }

        public Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            CommandType? commandType = null,
            CancellationToken ct = default)
        {
            return WithConnectionAsync(conn =>
                conn.ExecuteAsync(sql, param, commandType: commandType), ct);
        }
    }
}