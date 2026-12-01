
using System.Runtime.CompilerServices;

using Testing.Integration.Containers;

namespace Testing.Integration;

/// <summary>
/// Initializes container runtime configuration before integration tests
/// create any Testcontainers resources.
/// </summary>
internal static class IntegrationTestBootstrap
{
    #region Initialization

    // Test infrastructure must configure Testcontainers before any fixture
    // creates a container, so the automatic hook is intentional here.
#pragma warning disable CA2255
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void Initialize()
    {
        ContainerRuntime.Configure();
    }

    #endregion
}
