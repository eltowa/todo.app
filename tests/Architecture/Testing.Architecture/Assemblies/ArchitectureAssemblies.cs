namespace Testing.Architecture.Assemblies;

/// <summary>
/// Helpers for selecting assemblies to inspect in architecture tests.
/// </summary>
public static class ArchitectureAssemblies
{
    /// <summary>
    /// Returns the assembly that contains the supplied marker type.
    /// A marker can be any stable public type from the production project.
    /// </summary>
    public static Assembly FromMarker<TMarker>()
    {
        return typeof(TMarker).Assembly;
    }

    /// <summary>
    /// Returns distinct assemblies for the supplied marker types.
    /// </summary>
    public static IReadOnlyList<Assembly> FromMarkers(
        params Type[] markerTypes)
    {
        ArgumentNullException.ThrowIfNull(markerTypes);

        if (markerTypes.Length == 0)
        {
            throw new ArgumentException(
                "At least one marker type must be supplied.",
                nameof(markerTypes));
        }

        if (markerTypes.Any(static type => type is null))
        {
            throw new ArgumentException(
                "Marker types cannot contain null values.",
                nameof(markerTypes));
        }

        return markerTypes
            .Select(static type => type.Assembly)
            .Distinct()
            .OrderBy(static assembly => assembly.GetName().Name,
                StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>
    /// Loads an assembly by its simple or fully-qualified assembly name.
    /// </summary>
    public static Assembly Load(string assemblyName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);

        try
        {
            return Assembly.Load(new AssemblyName(assemblyName));
        }
        catch (Exception exception) when (
            exception is FileNotFoundException or
            FileLoadException or
            BadImageFormatException)
        {
            throw new InvalidOperationException(
                $"Could not load assembly '{assemblyName}' for architecture testing.",
                exception);
        }
    }
}
