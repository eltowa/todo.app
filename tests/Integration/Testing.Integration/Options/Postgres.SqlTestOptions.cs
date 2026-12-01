
namespace Testing.Integration.Fixtures;

/// <summary>
/// Configuration options for the PostgreSQL integration-test container.
/// </summary>
public sealed class PostgreSqlTestOptions
{
    #region Configuration

    public const string SectionName =
        "Testing:Integration:PostgreSql";

    public string Image { get; set; } =
        "postgres:18.7-alpine3.24";

    public string Database { get; set; } = "resys_test";

    public string Username { get; set; } = "postgres";

    public string Password { get; set; } = "postgres";

    #endregion

    #region Validation

    /// <summary>
    /// Returns configuration errors, or an empty collection when valid.
    /// </summary>
    public IReadOnlyList<string> Validate()
    {
        List<string> errors = [];

        if (string.IsNullOrWhiteSpace(Image))
            errors.Add("Image must not be empty.");

        if (string.IsNullOrWhiteSpace(Database))
            errors.Add("Database must not be empty.");

        if (string.IsNullOrWhiteSpace(Username))
            errors.Add("Username must not be empty.");

        if (string.IsNullOrWhiteSpace(Password))
            errors.Add("Password must not be empty.");

        return errors;
    }

    #endregion
}
