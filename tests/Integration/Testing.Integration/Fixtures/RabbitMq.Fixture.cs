
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.Extensions.DependencyInjection;

using RabbitMQ.Client;

namespace Testing.Integration.Fixtures;

/// <summary>
/// Owns a disposable RabbitMQ container for integration and end-to-end tests.
/// </summary>
public sealed class RabbitMqFixture : IAsyncDisposable
{
    #region Constants

    private const int ContainerPort = 5672;
    private const string Username = "guest";
    private const string Password = "guest";

    private static readonly TimeSpan StartupTimeout =
        TimeSpan.FromSeconds(60);

    private static readonly TimeSpan RetryInterval =
        TimeSpan.FromMilliseconds(500);

    #endregion

    #region Fields

    private readonly IContainer _container;
    private bool _started;
    private bool _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the RabbitMQ container definition.
    /// </summary>
    public RabbitMqFixture(RabbitMqTestOptions? options = null)
    {
        options ??= new RabbitMqTestOptions();

        ValidateOptions(options);

        _container = new ContainerBuilder(options.Image)
            .WithPortBinding(ContainerPort, assignRandomHostPort: true)
            .WithEnvironment("RABBITMQ_DEFAULT_USER", Username)
            .WithEnvironment("RABBITMQ_DEFAULT_PASS", Password)
            .WithWaitStrategy(
                Wait.ForUnixContainer()
                    .UntilExternalTcpPortIsAvailable(ContainerPort))
            .Build();
    }

    #endregion

    #region Connection

    /// <summary>
    /// Gets the AMQP connection URI for the running container.
    /// </summary>
    public string ConnectionString
    {
        get
        {
            ThrowIfDisposed();

            return $"amqp://{Username}:{Password}@" +
                   $"{_container.Hostname}:" +
                   $"{_container.GetMappedPublicPort(ContainerPort)}/";
        }
    }

    #endregion

    #region Lifecycle

    /// <summary>
    /// Starts RabbitMQ and waits until an AMQP connection succeeds.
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

        var factory = new ConnectionFactory
        {
            Uri = new Uri(ConnectionString)
        };

        DateTimeOffset deadline =
            DateTimeOffset.UtcNow.Add(StartupTimeout);

        while (DateTimeOffset.UtcNow < deadline)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await using IConnection connection =
                    await factory.CreateConnectionAsync(
                        cancellationToken);

                _started = true;
                return;
            }
            catch (Exception exception) when (
                exception is not OperationCanceledException
                && DateTimeOffset.UtcNow < deadline)
            {
                await Task.Delay(RetryInterval, cancellationToken);
            }
        }

        throw new TimeoutException(
            $"RabbitMQ did not become ready within {StartupTimeout}.");
    }

    #endregion

    #region Validation

    private static void ValidateOptions(RabbitMqTestOptions options)
    {
        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid RabbitMQ fixture options: "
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
/// DI registration for the RabbitMQ integration fixture.
/// </summary>
public static class RabbitMqFixtureExtensions
{
    #region Registration

    public static IServiceCollection AddRabbitMqTestFixture(
        this IServiceCollection services,
        Action<RabbitMqTestOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new RabbitMqTestOptions();
        configure?.Invoke(options);

        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid RabbitMQ fixture options: "
                + string.Join(" ", errors));
        }

        services.AddSingleton(options);

        services.AddSingleton<RabbitMqFixture>(provider =>
            new RabbitMqFixture(
                provider.GetRequiredService<RabbitMqTestOptions>()));

        return services;
    }

    #endregion
}
