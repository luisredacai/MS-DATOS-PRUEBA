using Dapper;
using infrastructure.Persistence.Factory;
using infrastructure.Persistence.Helpers;
using System.Data;

namespace infrastructure.Persistence;

public sealed class PostgresWrapper : IPostgresWrapper
{
    private readonly IPostgresConnectionFactory connectionFactory;

    public PostgresWrapper(IPostgresConnectionFactory connectionFactory)
        => this.connectionFactory = connectionFactory;

    public Task<IReadOnlyList<T>> QueryFunctionAsync<T>(
        string functionProcedure,
        object? parameters = null,
        IDbTransaction? transaction = null,
        CancellationToken cancellationToken = default)
        => QueryAsync<T>(
            PostgresCommandSpec.Function(functionProcedure, parameters),
            transaction,
            cancellationToken);

    public Task<IReadOnlyList<T>> QueryProcedureAsync<T>(
        string procedureProcedure,
        object? parameters = null,
        IDbTransaction? transaction = null,
        CancellationToken cancellationToken = default)
        => QueryAsync<T>(
            PostgresCommandSpec.StoredProcedure(procedureProcedure, parameters),
            transaction,
            cancellationToken);

    private async Task<IReadOnlyList<T>> QueryAsync<T>(
           PostgresCommandSpec command,
           IDbTransaction? transaction,
           CancellationToken cancellationToken)
    {
        CommandDefinition definition = PostgresHelper.BuildCommandDefinition(command, transaction, cancellationToken);

        if (transaction?.Connection is IDbConnection txConn)
        {
            var txRows = await txConn.QueryAsync<T>(definition);
            return txRows.AsList();
        }

        using IDbConnection connection =
            await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<T>(definition);
        return rows.AsList();
    }

}
