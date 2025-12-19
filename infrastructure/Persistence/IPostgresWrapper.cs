using System.Data;

namespace infrastructure.Persistence;

public interface IPostgresWrapper
{
    Task<IReadOnlyList<T>> QueryFunctionAsync<T>(
        string functionProcedure, 
        object? parameters = null,
        IDbTransaction? transaction = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> QueryProcedureAsync<T>(
        string procedureProcedure,
        object? parameters = null,
        IDbTransaction? transaction = null,
        CancellationToken cancellationToken = default); 
}
