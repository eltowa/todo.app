
namespace Testing.Integration.Fixtures;

/// <summary>
/// Configuration options for the RabbitMQ integration-test container.
/// </summary>
public sealed class RabbitMqTestOptions
{
    #region Configuration

    public const string SectionName =
        "Testing:Integration:RabbitMq";

    public string Image { get; set; } =
        "rabbitmq:4.4.1-management-alpine";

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
