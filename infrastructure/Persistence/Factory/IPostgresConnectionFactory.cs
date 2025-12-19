using System.Data.Common;

namespace infrastructure.Persistence.Factory;

public interface IPostgresConnectionFactory
{
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
