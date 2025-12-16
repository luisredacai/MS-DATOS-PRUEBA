using System.Text.Json;

namespace infrastructure.Utils
{
    public static class Function
    {
        public static JsonDocument ConvertToJsonDocument<T>(T value) => JsonDocument.Parse(JsonSerializer.Serialize(value));
        public static string BuildQueryParameters(JsonDocument requestParameters) => string.Join("&", requestParameters.RootElement.EnumerateObject().Select(param =>
        {
            string value = param.Value.ValueKind switch
            {
                JsonValueKind.String => param.Value.GetString()!,
                JsonValueKind.Number => param.Value.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => string.Empty,
                JsonValueKind.Object => param.Value.GetRawText(),
                JsonValueKind.Array => param.Value.GetRawText(),
                _ => string.Empty
            };
            return $"{Uri.EscapeDataString(param.Name)}={Uri.EscapeDataString(value)}";
        }));
        public static JsonDocument ExtractData(JsonDocument json) => JsonDocument.Parse(json.RootElement.GetProperty("data").GetRawText());
    }
    public static class ConstantHelpers
    {
        public static readonly string Success = "Exito";
    }
}
