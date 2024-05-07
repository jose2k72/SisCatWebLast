using Contracts;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Services
{
    public class QueriesBase<T>: IQueriesBase<T>
    {
        private readonly string? _connectionString;

        public QueriesBase(string? connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<T>> ExecuteQueryAsync(string sql, object? parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await connection.QueryAsync<T>(sql, parameters, null, 300);
            await connection.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<K>> ExecuteQueryAsync<K>(string sql, object? parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await connection.QueryAsync<K>(sql, parameters, null, 300);
            await connection.CloseAsync();
            return result;
        }

        public async Task<K> ExecuteQueryFirstAsync<K>(string sql, object? parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await connection.QueryFirstAsync<K>(sql, parameters, null, 300);
            await connection.CloseAsync();
            return result;
        }

        public async Task<T> ExecuteDbAction<R>(Func<IDbConnection, Task<T>> action)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await action(connection);
            await connection.CloseAsync();
            return result;
        }
    }
}
