using BuildingBlock.Clock.Abstractions;
using BuildingBlock.Clock.Providers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BuildingBlock.Clock.Extensions;

public static class IdGeneratorExtension
{
    /// <summary>
    /// Registers the ID generator.
    /// Existing registrations win, so tests can replace them before or after this call.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddIdGenerator(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IIdGenerator, GuidIdGenerator>();
        return services;
    }
}