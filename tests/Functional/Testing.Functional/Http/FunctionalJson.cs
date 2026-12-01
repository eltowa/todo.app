namespace Testing.Functional.Http;

/// <summary>
/// Shared JSON serialization settings for functional HTTP requests and responses.
/// Uses the ASP.NET Core web defaults (camel-case property names).
/// </summary>
public static class FunctionalJson
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
}
