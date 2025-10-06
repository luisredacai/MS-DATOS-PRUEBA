using System.Data;
using Dapper;

namespace Infrastructure.Persistence;

public interface IDapperWrapper
{
    Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null);
    Task<T?> QueryFirstOrDefaultAsync<T>(string storedProcedure, object? parameters = null);
    Task<(IEnumerable<T1> first, IEnumerable<T2> second)> QueryMultipleAsync<T1, T2>(string storedProcedure, object? parameters = null);
    Task<int> ExecuteAsync(string storedProcedure, object? parameters = null);
    Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null);
    Task<T> ExecuteInTransactionAsync<T>(Func<IDbConnection, IDbTransaction, Task<T>> operation);
    Task ExecuteInTransactionAsync(Func<IDbConnection, IDbTransaction, Task> operation);
    Task<IDbConnection> GetConnectionAsync();
    Task<TResult> UseGridReaderAsync<TResult>(string storedProcedure, object? parameters, Func<SqlMapper.GridReader, Task<TResult>> consume, int? commandTimeoutSeconds = null);
}
