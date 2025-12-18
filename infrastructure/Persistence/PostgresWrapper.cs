using System.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace infrastructure.Persistence;

public class PostgresWrapper : IPostgresWrapper
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionStringKey;

    public PostgresWrapper(
        IConfiguration configuration,
        string connectionStringKey = "ConnectionStrings:PostgresConnection")
    {
        _configuration = configuration;
        _connectionStringKey = connectionStringKey;
    }

    public async Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null)
    {
        using NpgsqlConnection connection = await GetPostgresConnectionAsync();
        var result = await connection.QueryAsync<T>(
            storedProcedure,
            parameters,
            commandType: CommandType.StoredProcedure);
        return result;
    }


    public async Task<IDbConnection> GetConnectionAsync()
    {
        return await GetPostgresConnectionAsync();
    }

    private async Task<NpgsqlConnection> GetPostgresConnectionAsync()
    {
        string connectionString = GetConnectionString();
        NpgsqlConnection connection = new(connectionString);
        await connection.OpenAsync();
        return connection;
    }

    private string GetConnectionString()
    {
        string connectionString = _configuration[_connectionStringKey] ?? string.Empty;

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{_connectionStringKey}' not found or is empty");
        }

        return connectionString;
    }
}
