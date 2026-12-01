using BuildingBlock.Functional.Results;
using Testing.Architecture.Exceptions;

namespace Testing.Architecture.Assertions;

/// <summary>
/// Framework-independent assertion helpers for NetArchTest results.
/// These helpers throw a descriptive exception, which xUnit, NUnit,
/// MSTest, or another test framework will report as a failed test.
/// </summary>
public static class ArchitectureRuleAssertions
{
    /// <summary>
    /// Throws an <see cref="ArchitectureViolationException"/> when the
    /// supplied NetArchTest result indicates a violation.
    /// </summary>
    public static void AssertSuccessful(
        TestResult result,
        string ruleName,
        string? rationale = null)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(ruleName, nameof(ruleName));

        if (result.IsSuccessful)
        {
            return;
        }

        var violatingTypes = result.FailingTypeNames ?? Array.Empty<string>();
        var message = BuildFailureMessage(ruleName, violatingTypes, rationale);

        throw new ArchitectureViolationException(
            ruleName,
            violatingTypes,
            message);
    }

    /// <summary>
    /// Builds a failure message containing the rule name and offending types.
    /// Can be used with a test framework's native assertion methods as well.
    /// </summary>
    public static string BuildFailureMessage(
        string ruleName,
        IEnumerable<string>? violatingTypes,
        string? rationale = null)
    {
        ResultGuard.ParameterRequired(ruleName, nameof(ruleName));

        var offenders = violatingTypes?
            .Where(static name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(static name => name, StringComparer.Ordinal)
            .ToArray() ?? Array.Empty<string>();

        var message = $"Architecture rule failed: {ruleName}.";

        if (!string.IsNullOrWhiteSpace(rationale))
        {
            message += $" {rationale.Trim()}";
        }

        message += offenders.Length == 0
            ? " No violating type names were returned by the rule engine."
            : $" Violating types: {string.Join(", ", offenders)}.";

        return message;
    }
}
