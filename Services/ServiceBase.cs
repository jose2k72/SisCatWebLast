using Contracts;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Services
{
    public class ServiceBase<T>: IServiceBase<T>
    {
        private readonly string? _connectionString;

        public ServiceBase(string? connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<T>> ExecuteQueryAsync(string sql, object? parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await connection.QueryAsync<T>(sql, parameters);
            return result;
        }
    }
}
