using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace infrastructure.Persistence;

public class DapperWrapper : IDapperWrapper
{
    private readonly IConfiguration configuration;
    private readonly string connectionStringKey;

    public DapperWrapper(IConfiguration configuration, string connectionStringKey = "ConnectionStrings:DefaultConnection")
    {
        this.configuration = configuration;
        this.connectionStringKey = connectionStringKey;
    }

    public async Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        return await connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string storedProcedure, object? parameters = null)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<(IEnumerable<T1> first, IEnumerable<T2> second)> QueryMultipleAsync<T1, T2>(string storedProcedure, object? parameters = null)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        List<T1> firstResult = new List<T1>();
        List<T2> secondResult = new List<T2>();

        try
        {
            using SqlMapper.GridReader multi = await connection.QueryMultipleAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);

            // Intentar leer el primer conjunto de resultados si está disponible
            if (!multi.IsConsumed)
            {
                firstResult = (await multi.ReadAsync<T1>()).AsList();
            }

            // Intentar leer el segundo conjunto de resultados si está disponible
            if (!multi.IsConsumed)
            {
                secondResult = (await multi.ReadAsync<T2>()).AsList();
            }
        }
        catch (Exception ex)
        {
            // Log del error si es necesario
            throw new InvalidOperationException($"Error al leer resultados múltiples del SP {storedProcedure}: {ex.Message}", ex);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }

        return (firstResult, secondResult);
    }

    public async Task<int> ExecuteAsync(string storedProcedure, object? parameters = null)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        return await connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        return await connection.ExecuteScalarAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<IDbTransaction, Task<T>> operation)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            T result = await operation(transaction);
            transaction.Commit();
            return result;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task ExecuteInTransactionAsync(Func<IDbTransaction, Task> operation)
    {
        using SqlConnection connection = await GetSqlConnectionAsync();
        using IDbTransaction transaction = connection.BeginTransaction();
        try
        {
            await operation(transaction);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<IDbConnection> GetConnectionAsync()
    {
        return await GetSqlConnectionAsync();
    }

    private async Task<SqlConnection> GetSqlConnectionAsync()
    {
        string connectionString = GetConnectionString();
        SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        return connection;
    }

    private string GetConnectionString()
    {
        string connectionString = configuration[connectionStringKey] ?? string.Empty;
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException($"Connection string '{connectionStringKey}' not found or is empty");
        }
        return connectionString;
    }

    public async Task<TOutput> ExecuteWithOutputAndInputAsync<TInput, TOutput>(
    string storedProcedure,
    TInput inputParameters,
    Action<DynamicParameters> outputConfiguration,
    string outputParameterName)
    {
        DynamicParameters dapperParams = new DynamicParameters(inputParameters);
        outputConfiguration(dapperParams);

        using SqlConnection connection = await GetSqlConnectionAsync();

        await connection.ExecuteAsync(
            storedProcedure,
            dapperParams,
            commandType: CommandType.StoredProcedure
        );

        if (dapperParams.ParameterNames.Contains(outputParameterName.TrimStart('@')))
        {
            return dapperParams.Get<TOutput>(outputParameterName);
        }

        throw new InvalidOperationException($"El parámetro de salida '{outputParameterName}' no se pudo leer después de la ejecución.");
    }

    public async Task<Dictionary<string, object>> ExecuteWithOutputAsync<TInput>(
        string storedProcedure,
        TInput inputParameters,
        Action<DynamicParameters> outputConfiguration,
        params string[] outputParameterNames)
    {
        DynamicParameters dapperParams = new DynamicParameters(inputParameters);
        outputConfiguration(dapperParams);

        using SqlConnection connection = await GetSqlConnectionAsync();

        await connection.ExecuteAsync(
            storedProcedure,
            dapperParams,
            commandType: CommandType.StoredProcedure
        );

        var results = new Dictionary<string, object>();

        foreach (var paramName in outputParameterNames)
        {
            var cleanParamName = paramName.TrimStart('@');
            if (dapperParams.ParameterNames.Contains(cleanParamName))
            {
                results[cleanParamName] = dapperParams.Get<object>(cleanParamName);
            }
        }

        return results;
    }
}