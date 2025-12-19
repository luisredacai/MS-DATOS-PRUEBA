using Dapper;
using System.Data;

namespace infrastructure.Persistence.Helpers
{
    public static class PostgresHelper
    {
        public static CommandDefinition BuildCommandDefinition(
            PostgresCommandSpec command,
            IDbTransaction? transaction,
            CancellationToken cancellationToken)
        {
            string sql;
            object? dapperParams = command.Parameters;

            switch (command.Kind)
            {
                case PostgresCommandKind.StoredProcedure:
                    sql = BuildProcedureCall(command.NameOrSql, command.Parameters);
                    break;

                case PostgresCommandKind.Function:
                    sql = BuildFunctionCall(command.NameOrSql, command.Parameters);
                    break;

                default:
                    sql = command.NameOrSql;
                    break;
            } 

            if (command.Parameters is FunctionCallParameters fn)
                dapperParams = fn.Parameters;

            return new CommandDefinition(
                commandText: sql,
                parameters: dapperParams,
                transaction: transaction,
                commandType: CommandType.Text,
                cancellationToken: cancellationToken);
        } 

        /// <summary>
        /// Builds a PostgreSQL CALL statement for PROCEDURES
        /// </summary>
        private static string BuildProcedureCall(string procedureName, object? parameters)
        {
            if (parameters is null)
                return $"CALL {procedureName}();";

            if (parameters is FunctionCallParameters fn)
            {
                var args = string.Join(", ",
                    fn.Names.Select(n => $"{n} := @{n}"));

                return $"CALL {procedureName}({args});";
            }

            throw new InvalidOperationException(
                "Stored procedure parameters must be FunctionCallParameters");
        } 

        /// <summary>
        /// Builds a PostgreSQL SELECT statement for FUNCTIONS.
        /// - RETURNS void     → SELECT function(...)
        /// - RETURNS TABLE    → SELECT * FROM function(...)
        /// 
        /// NOTE:
        /// This helper assumes RETURNS void or scalar.
        /// If you need SELECT * FROM, create a separate spec flag.
        /// </summary>
        private static string BuildFunctionCall(string functionName, object? parameters)
        {
            if (parameters is null)
                return $"SELECT * FROM {functionName}();";

            if (parameters is FunctionCallParameters fn)
            {
                var args = string.Join(", ",
                    fn.Names.Select(n => $"{n} := @{n}"));

                return $"SELECT * FROM {functionName}({args});";
            }

            throw new InvalidOperationException(
                "Function parameters must be FunctionCallParameters");
        }
    }
}
