
using System.Diagnostics;

namespace Testing.Integration.Containers;

public enum ContainerRuntimeKind
{
    Unknown,
    Docker,
    Podman
}

/// <summary>
/// Detects and configures the container runtime used by Testcontainers.
///
/// Docker and Podman both expose a Docker-compatible API. Testcontainers
/// can therefore use either runtime through the DOCKER_HOST environment
/// variable.
/// </summary>
public static class ContainerRuntime
{
    #region Constants

    private const string DockerHostVariable = "DOCKER_HOST";
    private const string RyukDisabledVariable = "TESTCONTAINERS_RYUK_DISABLED";

    private const string DockerSocket = "unix:///var/run/docker.sock";

    private const string PodmanSocketFileName = "podman.sock";

    private static readonly TimeSpan PodmanStartupTimeout =
        TimeSpan.FromSeconds(10);

    private static readonly TimeSpan PodmanStartupPollInterval =
        TimeSpan.FromMilliseconds(200);

    #endregion

    #region State

    private static readonly object SyncRoot = new();

    private static bool _configured;
    private static Process? _podmanService;

    /// <summary>
    /// Gets the runtime selected during configuration.
    /// </summary>
    public static ContainerRuntimeKind Kind { get; private set; }
        = ContainerRuntimeKind.Unknown;

    /// <summary>
    /// Gets the Docker-compatible endpoint selected during configuration.
    /// </summary>
    public static string? Endpoint { get; private set; }

    #endregion

    #region Public API

    /// <summary>
    /// Detects the available container runtime and configures Testcontainers.
    ///
    /// Call this once, before creating any Testcontainers instances.
    /// Repeated calls are safe and do not start additional Podman services.
    /// </summary>
    public static void Configure()
    {
        lock (SyncRoot)
        {
            if (_configured)
            {
                return;
            }

            var decision = Detect();

            if (decision.Kind == ContainerRuntimeKind.Unknown)
            {
                throw new InvalidOperationException(
                    "No supported container runtime was detected. " +
                    "Install Docker or Podman, or configure DOCKER_HOST.");
            }

            Kind = decision.Kind;
            Endpoint = decision.Endpoint;

            Environment.SetEnvironmentVariable(
                DockerHostVariable,
                decision.Endpoint);

            ConfigureRyuk(decision.Kind);

            _configured = true;
        }
    }

    #endregion

    #region Runtime Detection

    /// <summary>
    /// Determines which container runtime and endpoint should be used.
    ///
    /// Explicit DOCKER_HOST configuration takes precedence. Otherwise,
    /// the method checks known Docker and Podman socket locations.
    /// </summary>
    private static RuntimeDecision Detect()
    {
        // Respect an explicitly configured Docker-compatible endpoint.
        var configuredHost =
            Environment.GetEnvironmentVariable(DockerHostVariable);

        if (!string.IsNullOrWhiteSpace(configuredHost))
        {
            var kind = DetectRuntimeFromEndpoint(configuredHost);

            return new RuntimeDecision(kind, configuredHost);
        }

        // Prefer a standard Docker socket when available.
        if (File.Exists("/var/run/docker.sock"))
        {
            return new RuntimeDecision(
                ContainerRuntimeKind.Docker,
                DockerSocket);
        }

        // Check the standard rootless Podman socket.
        var podmanSocket = GetPodmanSocketPath();

        if (!string.IsNullOrWhiteSpace(podmanSocket)
            && File.Exists(podmanSocket))
        {
            return new RuntimeDecision(
                ContainerRuntimeKind.Podman,
                ToUnixSocketEndpoint(podmanSocket));
        }

        // Check the standard rootful Podman socket.
        const string rootfulPodmanSocket = "/run/podman/podman.sock";

        if (File.Exists(rootfulPodmanSocket))
        {
            return new RuntimeDecision(
                ContainerRuntimeKind.Podman,
                ToUnixSocketEndpoint(rootfulPodmanSocket));
        }

        // If Podman is installed but its API socket is not running,
        // start a private API service for this test process.
        if (IsCommandAvailable("podman"))
        {
            var socket = GetPodmanSocketPath();

            if (!string.IsNullOrWhiteSpace(socket))
            {
                StartPodmanService(socket);

                return new RuntimeDecision(
                    ContainerRuntimeKind.Podman,
                    ToUnixSocketEndpoint(socket));
            }
        }

        return new RuntimeDecision(
            ContainerRuntimeKind.Unknown,
            string.Empty);
    }

    /// <summary>
    /// Infers the runtime from a configured endpoint.
    /// </summary>
    private static ContainerRuntimeKind DetectRuntimeFromEndpoint(
        string endpoint)
    {
        var normalized = endpoint.ToLowerInvariant();

        if (normalized.Contains("podman", StringComparison.Ordinal))
        {
            return ContainerRuntimeKind.Podman;
        }

        // An explicit Docker-compatible endpoint is treated as Docker
        // unless its endpoint clearly identifies Podman.
        return ContainerRuntimeKind.Docker;
    }

    /// <summary>
    /// Gets the default rootless Podman socket path.
    /// </summary>
    private static string? GetPodmanSocketPath()
    {
        var runtimeDirectory =
            Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");

        if (string.IsNullOrWhiteSpace(runtimeDirectory))
        {
            return null;
        }

        return Path.Combine(
            runtimeDirectory,
            "podman",
            PodmanSocketFileName);
    }

    /// <summary>
    /// Converts a Unix socket path into a Docker-compatible endpoint.
    /// </summary>
    private static string ToUnixSocketEndpoint(string socketPath)
    {
        return $"unix://{socketPath}";
    }

    #endregion

    #region Podman Service

    /// <summary>
    /// Starts the Podman Docker-compatible API service.
    ///
    /// This is only used when the Podman CLI exists but its socket
    /// is not already available.
    /// </summary>
    private static void StartPodmanService(string socketPath)
    {
        var socketDirectory = Path.GetDirectoryName(socketPath);

        if (string.IsNullOrWhiteSpace(socketDirectory))
        {
            throw new InvalidOperationException(
                $"Invalid Podman socket path: {socketPath}");
        }

        Directory.CreateDirectory(socketDirectory);

        // Remove a stale socket left behind by an earlier process.
        if (File.Exists(socketPath))
        {
            File.Delete(socketPath);
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "podman",
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add("system");
        startInfo.ArgumentList.Add("service");
        startInfo.ArgumentList.Add("--time=0");
        startInfo.ArgumentList.Add(ToUnixSocketEndpoint(socketPath));

        _podmanService = Process.Start(startInfo)
            ?? throw new InvalidOperationException(
                "Failed to start the Podman API service.");

        WaitForPodmanSocket(socketPath, _podmanService);

        // Stop the service when the test process exits.
        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            StopPodmanService();
        };
    }

    /// <summary>
    /// Waits until the Podman API socket becomes available.
    /// </summary>
    private static void WaitForPodmanSocket(
        string socketPath,
        Process process)
    {
        var timeout = Stopwatch.StartNew();

        while (timeout.Elapsed < PodmanStartupTimeout)
        {
            if (process.HasExited)
            {
                throw new InvalidOperationException(
                    "The Podman API service exited unexpectedly.");
            }

            if (File.Exists(socketPath))
            {
                return;
            }

            Thread.Sleep(PodmanStartupPollInterval);
        }

        StopPodmanService();

        throw new TimeoutException(
            $"Podman API socket was not created within " +
            $"{PodmanStartupTimeout.TotalSeconds} seconds: {socketPath}");
    }

    /// <summary>
    /// Stops the Podman API service if this class started it.
    /// </summary>
    private static void StopPodmanService()
    {
        lock (SyncRoot)
        {
            if (_podmanService is null)
            {
                return;
            }

            try
            {
                if (!_podmanService.HasExited)
                {
                    _podmanService.Kill(entireProcessTree: true);
                    _podmanService.WaitForExit(2_000);
                }
            }
            catch
            {
                // Process shutdown should not mask test results.
            }
            finally
            {
                _podmanService.Dispose();
                _podmanService = null;
            }
        }
    }

    #endregion

    #region Testcontainers Configuration

    /// <summary>
    /// Disables Ryuk by default when using Podman.
    ///
    /// An explicitly supplied TESTCONTAINERS_RYUK_DISABLED value is
    /// respected so CI environments can override the default.
    /// </summary>
    private static void ConfigureRyuk(ContainerRuntimeKind kind)
    {
        if (kind != ContainerRuntimeKind.Podman)
        {
            return;
        }

        var configuredValue =
            Environment.GetEnvironmentVariable(RyukDisabledVariable);

        if (string.IsNullOrWhiteSpace(configuredValue))
        {
            Environment.SetEnvironmentVariable(
                RyukDisabledVariable,
                "true");
        }
    }

    #endregion

    #region Command Utilities

    /// <summary>
    /// Checks whether a command is available on PATH.
    /// </summary>
    private static bool IsCommandAvailable(string command)
    {
        var path = Environment.GetEnvironmentVariable("PATH");

        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var executableNames = OperatingSystem.IsWindows()
            ? new[] { $"{command}.exe", $"{command}.cmd", command }
            : new[] { command };

        return path
            .Split(Path.PathSeparator)
            .Where(directory => !string.IsNullOrWhiteSpace(directory))
            .SelectMany(directory =>
                executableNames.Select(name =>
                    Path.Combine(directory, name)))
            .Any(File.Exists);
    }

    #endregion

    #region Decision Model

    /// <summary>
    /// Represents the runtime detection result.
    /// </summary>
    private sealed record RuntimeDecision(
        ContainerRuntimeKind Kind,
        string Endpoint);

    #endregion
}
