namespace Testing.Architecture.Exceptions;

/// <summary>
/// Exception raised when an architecture rule is not satisfied.
/// </summary>
public sealed class ArchitectureViolationException : Exception
{
    public string RuleName { get; }

    public IReadOnlyList<string> ViolatingTypes { get; }

    public ArchitectureViolationException(
        string ruleName,
        IEnumerable<string> violatingTypes,
        string message)
        : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleName);
        ArgumentNullException.ThrowIfNull(violatingTypes);

        RuleName = ruleName;
        ViolatingTypes = violatingTypes
            .Where(static name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray();
    }
}
