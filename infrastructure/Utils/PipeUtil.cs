using System.Globalization;

namespace infrastructure.Utils;

public static class PipeUtil
{
    public static string FormatParameters(bool trailingPipe, params object?[] parameters)
    {
        string[] values = new string[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
            values[i] = ConvertToInvariantString(parameters[i]);
        string joined = string.Join("|", values);

        if (trailingPipe)
            return joined + "|"; 

        return joined;
    }

    private static string ConvertToInvariantString(object? value)
    {
        if (value is null)
            return string.Empty;

        if (value is IFormattable formattable)
            return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;

        return value.ToString() ?? string.Empty;
    }
}
