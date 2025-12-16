namespace infrastructure.Utils;

public static class StoredProcedureUtil
{
    public static string FormatParameters(params object[] parameters)
    {
        return string.Join("|", parameters);
    }
}
