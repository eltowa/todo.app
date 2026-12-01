namespace Testing.Functional.Http;

/// <summary>Convenience methods for JSON-based functional HTTP tests.</summary>
public static class HttpClientExtensions
{
    public static Task<TResponse?> GetJsonAsync<TResponse>(
        this HttpClient client,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestUri);

        return client.GetFromJsonAsync<TResponse>(
            requestUri,
            FunctionalJson.Options,
            cancellationToken);
    }

    public static Task<HttpResponseMessage> PostJsonAsync<TRequest>(
        this HttpClient client,
        string requestUri,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestUri);

        return client.PostAsJsonAsync(
            requestUri,
            body,
            FunctionalJson.Options,
            cancellationToken);
    }

    public static Task<HttpResponseMessage> PutJsonAsync<TRequest>(
        this HttpClient client,
        string requestUri,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestUri);

        return client.PutAsJsonAsync(
            requestUri,
            body,
            FunctionalJson.Options,
            cancellationToken);
    }

    public static async Task<HttpResponseMessage> PatchJsonAsync<TRequest>(
        this HttpClient client,
        string requestUri,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestUri);

        using var request = new HttpRequestMessage(HttpMethod.Patch, requestUri)
        {
            Content = JsonContent.Create(body, options: FunctionalJson.Options)
        };

        // The request is disposed after SendAsync completes. The response
        // remains owned by the caller and should be disposed by the test.
        return await client.SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
    }

    public static Task<TResponse?> ReadJsonAsync<TResponse>(
        this HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(response);

        return response.Content.ReadFromJsonAsync<TResponse>(
            FunctionalJson.Options,
            cancellationToken);
    }

    /// <summary>
    /// Ensures a response is successful. On failure, throws an
    /// <see cref="HttpRequestException"/> containing the response body.
    /// The response remains owned by the caller.
    /// </summary>
    public static async Task<HttpResponseMessage> EnsureSuccessWithBodyAsync(
        this HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        var body = response.Content is null
            ? string.Empty
            : await response.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);

        var message = $"HTTP {(int)response.StatusCode} ({response.StatusCode})";
        if (!string.IsNullOrWhiteSpace(body))
        {
            message += $". Response body: {body}";
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
