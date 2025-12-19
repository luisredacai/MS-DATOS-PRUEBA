using System.Data;
using Dapper;
using infrastructure.Utils;

namespace infrastructure.Persistence.Helpers;

#region Soporte para funciones PostgreSQL

/// <summary>
/// Representa un argumento de función PostgreSQL (nombre exacto + valor)
/// </summary>
public readonly record struct FnArg(string Name, object? Value);

/// <summary>
/// Wrapper para llamadas a funciones con argumentos nombrados
/// </summary>
public sealed class FunctionCallParameters
{
    public required DynamicParameters Parameters { get; init; }
    public required IReadOnlyList<string> Names { get; init; }
}

#endregion

public static class DbParameters
{

    public static object Empty()
        => new DynamicParameters();

    /// <summary>
    /// Devuelve el objeto tal cual (útil cuando el wrapper no requiere metadata)
    /// </summary>
    public static object FromObject(object parameters)
        => parameters;


    /// <summary>
    /// Crea parámetros nombrados para funciones PostgreSQL.
    /// El nombre debe coincidir EXACTAMENTE con la firma de la función.
    /// </summary>
    public static FunctionCallParameters Fn(params FnArg[] args)
    {
        var dp = new DynamicParameters();
        var names = new List<string>(args.Length);

        foreach (var arg in args)
        {
            dp.Add(arg.Name, arg.Value);
            names.Add(arg.Name);
        }

        return new FunctionCallParameters
        {
            Parameters = dp,
            Names = names
        };
    }

    public static DynamicParameters FromPipeString(string? parametros)
    {
        var dp = new DynamicParameters();
        dp.Add("parametros", parametros ?? string.Empty, DbType.String);
        return dp;
    }

    public static DynamicParameters FromPipeValues(params object?[] values)
    {
        string parametros = PipeUtil.FormatParameters(true, values);
        return FromPipeString(parametros);
    }

    public static DynamicParameters FromPipeWithIndex(int indice, params object?[] values)
    {
        string parametros = PipeUtil.FormatParameters(true, values);

        var dp = new DynamicParameters();
        dp.Add("parametros", parametros, DbType.String);
        dp.Add("indice", indice, DbType.Int32);

        return dp;
    }
}
