using System.Data;

namespace infrastructure.Persistence;

public interface IPostgresWrapper
{
    Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null);
    Task<IDbConnection> GetConnectionAsync();
}
