using Microsoft.Extensions.Configuration;
using Npgsql; 
using System.Data.Common;

namespace infrastructure.Persistence.Factory
{
    public sealed class PostgresConnectionFactory : IPostgresConnectionFactory
    {
        private readonly IConfiguration configuration;
        private readonly string connectionStringKey;

        public PostgresConnectionFactory(
            IConfiguration configuration,
            string connectionStringKey = "ConnectionStrings:PostgresConnection")
        {
            this.configuration = configuration;
            this.connectionStringKey = connectionStringKey;
        }
         
        public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
        {
            string connectionString = configuration[connectionStringKey] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    $"Connection string '{connectionStringKey}' not found or is empty.");

            NpgsqlConnection connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            return connection;
        } 
    }
}
