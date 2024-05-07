using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IQueriesBase<T>
    {
        Task<IEnumerable<T>> ExecuteQueryAsync(string sql, object? parameters );
        Task<IEnumerable<K>> ExecuteQueryAsync<K>(string sql, object? parameters);
        Task<T> ExecuteDbAction<R>(Func<IDbConnection, Task<T>> action);
    }
}
