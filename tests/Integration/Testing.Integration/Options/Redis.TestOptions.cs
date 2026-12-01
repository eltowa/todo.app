
namespace Testing.Integration.Fixtures;

/// <summary>
/// Configuration options for the Redis integration-test container.
/// </summary>
public sealed class RedisTestOptions
{
    #region Configuration

    public const string SectionName =
        "Testing:Integration:Redis";

    public string Image { get; set; } =
        "redis:8.10.3-alpine";

    #endregion

    #region Validation

    public IReadOnlyList<string> Validate()
    {
        return string.IsNullOrWhiteSpace(Image)
            ? ["Image must not be empty."]
            : [];
    }

    #endregion
}
