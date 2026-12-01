
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.Extensions.DependencyInjection;

namespace Testing.Integration.Fixtures;

/// <summary>
/// Owns a disposable Redis container for integration tests.
/// Start once per test collection.
/// </summary>
public sealed class RedisFixture : IAsyncDisposable
{
    #region Constants

    private const int ContainerPort = 6379;

    #endregion

    #region Fields

    private readonly IContainer _container;
    private bool _started;
    private bool _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the Redis container definition.
    /// </summary>
    public RedisFixture(RedisTestOptions? options = null)
    {
        options ??= new RedisTestOptions();

        ValidateOptions(options);

        _container = new ContainerBuilder(options.Image)
            .WithPortBinding(ContainerPort, assignRandomHostPort: true)
            .WithWaitStrategy(
                Wait.ForUnixContainer()
                    .UntilExternalTcpPortIsAvailable(ContainerPort))
            .Build();
    }

    #endregion

    #region Connection

    /// <summary>
    /// Gets the host and mapped port of the running Redis container.
    /// </summary>
    public string ConnectionString
    {
        get
        {
            ThrowIfDisposed();

            return $"{_container.Hostname}:" +
                   $"{_container.GetMappedPublicPort(ContainerPort)}";
        }
    }

    #endregion

    #region Lifecycle

    /// <summary>
    /// Starts Redis. Call once per test collection.
    /// </summary>
    public async Task StartAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_started)
        {
            return;
        }

        await _container.StartAsync(cancellationToken);
        _started = true;
    }

    #endregion

    #region Validation

    private static void ValidateOptions(RedisTestOptions options)
    {
        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid Redis fixture options: "
                + string.Join(" ", errors));
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    #endregion

    #region Disposal

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        await _container.DisposeAsync();
    }

    #endregion
}

/// <summary>
/// DI registration for the Redis integration fixture.
/// </summary>
public static class RedisFixtureExtensions
{
    #region Registration

    public static IServiceCollection AddRedisTestFixture(
        this IServiceCollection services,
        Action<RedisTestOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new RedisTestOptions();
        configure?.Invoke(options);

        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid Redis fixture options: "
                + string.Join(" ", errors));
        }

        services.AddSingleton(options);

        services.AddSingleton<RedisFixture>(provider =>
            new RedisFixture(
                provider.GetRequiredService<RedisTestOptions>()));

        return services;
    }

    #endregion
}
