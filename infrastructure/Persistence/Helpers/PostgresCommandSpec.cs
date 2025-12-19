namespace infrastructure.Persistence.Helpers;

public enum PostgresCommandKind
{
    StoredProcedure,
    Function,
    Sql
}

public sealed class PostgresCommandSpec
{
    public PostgresCommandKind Kind { get; }
    public string NameOrSql { get; }
    public object? Parameters { get; }

    private PostgresCommandSpec(
        PostgresCommandKind kind,
        string nameOrSql,
        object? parameters)
    {
        Kind = kind;
        NameOrSql = nameOrSql;
        Parameters = parameters;
    }

    public static PostgresCommandSpec StoredProcedure(
        string storedProcedure,
        object? parameters = null)
    {
        return new PostgresCommandSpec(
            PostgresCommandKind.StoredProcedure,
            storedProcedure,
            parameters);
    }

    public static PostgresCommandSpec Function(
        string functionName,
        object? parameters = null)
    {
        return new PostgresCommandSpec(
            PostgresCommandKind.Function,
            functionName,
            parameters);
    }

    public static PostgresCommandSpec Sql(
        string sql,
        object? parameters = null)
    {
        return new PostgresCommandSpec(
            PostgresCommandKind.Sql,
            sql,
            parameters);
    }
}