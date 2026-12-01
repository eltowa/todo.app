namespace Testing.Functional.Authentication;

/// <summary>
/// Adds test identity headers to individual requests or an entire HttpClient.
/// These headers only have an effect when the application's test auth handler
/// is configured to read them.
/// </summary>
public static class TestIdentityHttpExtensions
{
    public const string UserHeaderName = "X-Test-User";
    public const string TenantHeaderName = "X-Test-Tenant";

    public static HttpRequestMessage WithTestIdentity(
        this HttpRequestMessage request,
        TestIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(identity);

        request.Headers.Remove(UserHeaderName);
        request.Headers.TryAddWithoutValidation(UserHeaderName, identity.UserId);

        request.Headers.Remove(TenantHeaderName);
        if (!string.IsNullOrWhiteSpace(identity.TenantId))
        {
            request.Headers.TryAddWithoutValidation(
                TenantHeaderName,
                identity.TenantId);
        }

        return request;
    }

    /// <summary>
    /// Sets default identity headers on a client. Prefer request-scoped headers
    /// when tests issue concurrent requests using different identities.
    /// </summary>
    public static HttpClient UseTestIdentity(
        this HttpClient client,
        TestIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(identity);

        client.DefaultRequestHeaders.Remove(UserHeaderName);
        client.DefaultRequestHeaders.TryAddWithoutValidation(
            UserHeaderName,
            identity.UserId);

        client.DefaultRequestHeaders.Remove(TenantHeaderName);
        if (!string.IsNullOrWhiteSpace(identity.TenantId))
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation(
                TenantHeaderName,
                identity.TenantId);
        }

        return client;
    }

    public static HttpClient ClearTestIdentity(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        client.DefaultRequestHeaders.Remove(UserHeaderName);
        client.DefaultRequestHeaders.Remove(TenantHeaderName);
        return client;
    }
}
