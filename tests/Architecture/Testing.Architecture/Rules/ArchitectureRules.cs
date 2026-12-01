namespace Testing.Architecture.Rules;

/// <summary>
/// Common architecture-rule factories built on NetArchTest.
/// Keep application-specific namespace names in the consuming test project.
/// </summary>
public static class ArchitectureRules
{
    /// <summary>
    /// Creates a rule that prevents types in a namespace (including its
    /// child namespaces) from depending on any forbidden namespace.
    /// </summary>
    public static TestResult MustNotDependOn(
        Assembly assembly,
        string sourceNamespacePrefix,
        params string[] forbiddenNamespacePrefixes)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceNamespacePrefix);
        ArgumentNullException.ThrowIfNull(forbiddenNamespacePrefixes);

        if (forbiddenNamespacePrefixes.Length == 0)
        {
            throw new ArgumentException(
                "At least one forbidden namespace must be supplied.",
                nameof(forbiddenNamespacePrefixes));
        }

        if (forbiddenNamespacePrefixes.Any(
            static name => string.IsNullOrWhiteSpace(name)))
        {
            throw new ArgumentException(
                "Forbidden namespaces cannot contain null, empty, or whitespace values.",
                nameof(forbiddenNamespacePrefixes));
        }

        return Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(sourceNamespacePrefix)
            .Or()
            .ResideInNamespaceStartingWith($"{sourceNamespacePrefix}.")
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenNamespacePrefixes)
            .GetResult();
    }

    /// <summary>
    /// Creates a rule that requires classes selected by a namespace prefix
    /// to be sealed.
    /// </summary>
    public static TestResult ClassesInNamespaceMustBeSealed(
        Assembly assembly,
        string namespacePrefix)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(namespacePrefix);

        return Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(namespacePrefix)
            .Or()
            .ResideInNamespaceStartingWith($"{namespacePrefix}.")
            .And()
            .AreClasses()
            .Should()
            .BeSealed()
            .GetResult();
    }

    /// <summary>
    /// Creates a rule that requires interfaces selected by a namespace
    /// prefix to use the supplied naming prefix.
    /// </summary>
    public static TestResult InterfacesInNamespaceMustStartWith(
        Assembly assembly,
        string namespacePrefix,
        string interfaceNamePrefix = "I")
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(namespacePrefix);
        ArgumentException.ThrowIfNullOrWhiteSpace(interfaceNamePrefix);

        return Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(namespacePrefix)
            .Or()
            .ResideInNamespaceStartingWith($"{namespacePrefix}.")
            .And()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith(interfaceNamePrefix)
            .GetResult();
    }
}
