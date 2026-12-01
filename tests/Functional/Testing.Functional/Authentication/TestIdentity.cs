namespace Testing.Functional.Authentication;

/// <summary>
/// Identity information understood by the shared test authentication handler.
/// The default header names match Testing.Integration's TestAuthHandler.
/// </summary>
public sealed record TestIdentity(string UserId, string? TenantId = null)
{
    public string UserId { get; init; } =
        string.IsNullOrWhiteSpace(UserId)
            ? throw new ArgumentException("A user ID is required.", nameof(UserId))
            : UserId;
}
