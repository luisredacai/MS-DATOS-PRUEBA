using Dapper;
using System.Data;

namespace infrastructure.Persistence;

public interface IDapperWrapper
{
    Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null);
    Task<T?> QueryFirstOrDefaultAsync<T>(string storedProcedure, object? parameters = null);
    Task<(IEnumerable<T1> first, IEnumerable<T2> second)> QueryMultipleAsync<T1, T2>(string storedProcedure, object? parameters = null);
    Task<int> ExecuteAsync(string storedProcedure, object? parameters = null);
    Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null);
    Task<T> ExecuteInTransactionAsync<T>(Func<IDbTransaction, Task<T>> operation);
    Task ExecuteInTransactionAsync(Func<IDbTransaction, Task> operation);
    Task<IDbConnection> GetConnectionAsync();
    Task<TOutput> ExecuteWithOutputAndInputAsync<TInput, TOutput>(string storedProcedure,TInput inputParameters,Action<DynamicParameters> outputConfiguration,string outputParameterName);
    Task<Dictionary<string, object>> ExecuteWithOutputAsync<TInput>(string storedProcedure,TInput inputParameters,Action<DynamicParameters> outputConfiguration,params string[] outputParameterNames);


}
