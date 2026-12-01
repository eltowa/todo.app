
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.Extensions.DependencyInjection;

using Npgsql;

using Respawn;

namespace Testing.Integration.Fixtures;

/// <summary>
/// Owns a disposable PostgreSQL container for integration tests.
/// Start once per test collection and reset data between tests.
/// </summary>
/// <remarks>
/// The fixture waits for PostgreSQL through its published host port.
/// This avoids container exec operations that may fail with rootless Podman.
/// </remarks>
public sealed class PostgresFixture : IAsyncDisposable
{
    #region Constants

    private const int ContainerPort = 5432;
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan RetryInterval = TimeSpan.FromMilliseconds(500);

    #endregion

    #region Fields

    private readonly IContainer _container;
    private readonly PostgreSqlTestOptions _options;

    private Respawner? _respawner;
    private bool _started;
    private bool _disposed;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the PostgreSQL container definition.
    /// </summary>
    public PostgresFixture(PostgreSqlTestOptions? options = null)
    {
        _options = options ?? new PostgreSqlTestOptions();
        ValidateOptions(_options);

        _container = new ContainerBuilder(_options.Image)
            .WithPortBinding(ContainerPort, assignRandomHostPort: true)
            .WithEnvironment("POSTGRES_DB", _options.Database)
            .WithEnvironment("POSTGRES_USER", _options.Username)
            .WithEnvironment("POSTGRES_PASSWORD", _options.Password)
            .WithWaitStrategy(
                Wait.ForUnixContainer()
                    .UntilExternalTcpPortIsAvailable(ContainerPort))
            .Build();
    }

    #endregion

    #region Connection

    /// <summary>
    /// Gets the connection string for the mapped PostgreSQL port.
    /// </summary>
    /// <remarks>
    /// This property is available after the container has started.
    /// </remarks>
    public string ConnectionString
    {
        get
        {
            ThrowIfDisposed();

            return new NpgsqlConnectionStringBuilder
            {
                Host = _container.Hostname,
                Port = _container.GetMappedPublicPort(ContainerPort),
                Database = _options.Database,
                Username = _options.Username,
                Password = _options.Password,
                Pooling = false
            }.ConnectionString;
        }
    }

    #endregion

    #region Lifecycle

    /// <summary>
    /// Starts PostgreSQL and waits until a database connection succeeds.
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

        DateTimeOffset deadline =
            DateTimeOffset.UtcNow.Add(StartupTimeout);

        while (DateTimeOffset.UtcNow < deadline)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await using var connection =
                    new NpgsqlConnection(ConnectionString);

                await connection.OpenAsync(cancellationToken);

                _started = true;
                return;
            }
            catch (NpgsqlException)
            {
                await Task.Delay(RetryInterval, cancellationToken);
            }
        }

        throw new TimeoutException(
            $"PostgreSQL did not become ready within {StartupTimeout}. " +
            $"Runtime: {Testing.Integration.Containers.ContainerRuntime.Kind}. " +
            $"Endpoint: {Testing.Integration.Containers.ContainerRuntime.Endpoint}");
    }

    #endregion

    #region Database Reset

    /// <summary>
    /// Resets data in the public schema while preserving the schema itself.
    /// </summary>
    public async Task ResetAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await using var connection =
            new NpgsqlConnection(ConnectionString);

        await connection.OpenAsync(cancellationToken);

        if (!await HasTablesAsync(connection, cancellationToken))
        {
            return;
        }

        _respawner ??= await Respawner.CreateAsync(
            connection,
            new RespawnerOptions
            {
                DbAdapter = DbAdapter.Postgres,
                SchemasToInclude = ["public"]
            });

        await _respawner.ResetAsync(connection);
    }

    private static async Task<bool> HasTablesAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using NpgsqlCommand command = connection.CreateCommand();

        command.CommandText = """
            SELECT EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema = 'public'
                  AND table_type = 'BASE TABLE'
            );
            """;

        object? result =
            await command.ExecuteScalarAsync(cancellationToken);

        return result is true;
    }

    #endregion

    #region Validation

    private static void ValidateOptions(PostgreSqlTestOptions options)
    {
        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid PostgreSQL fixture options: "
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
/// DI registration for the PostgreSQL integration fixture.
/// </summary>
public static class PostgresFixtureExtensions
{
    #region Registration

    /// <summary>
    /// Registers PostgreSQL fixture options and the fixture itself.
    /// </summary>
    public static IServiceCollection AddPostgreSqlTestFixture(
        this IServiceCollection services,
        Action<PostgreSqlTestOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new PostgreSqlTestOptions();
        configure?.Invoke(options);

        IReadOnlyList<string> errors = options.Validate();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid PostgreSQL fixture options: "
                + string.Join(" ", errors));
        }

        services.AddSingleton(options);

        services.AddSingleton<PostgresFixture>(provider =>
            new PostgresFixture(
                provider.GetRequiredService<PostgreSqlTestOptions>()));

        return services;
    }

    #endregion
}
