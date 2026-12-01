using System.Security.Cryptography;
using System.Text;

namespace Testing.Unit.Identifiers;

/// <summary>
/// Creates identifiers for tests.
/// </summary>
public static class TestIds
{
    /// <summary>
    /// Creates a new, non-deterministic identifier.
    /// </summary>
    public static Guid NewGuid() => Guid.NewGuid();

    /// <summary>
    /// Creates a stable GUID from a string. The same input always produces
    /// the same output, making it useful for repeatable test data.
    /// </summary>
    /// <param name="value">Value from which to derive the identifier.</param>
    /// <param name="namespace">Optional namespace to avoid collisions between domains.</param>
    public static Guid DeterministicGuid(string value, string? @namespace = null)
    {
        ArgumentNullException.ThrowIfNull(value);

        var input = string.IsNullOrEmpty(@namespace)
            ? value
            : $"{@namespace}\0{value}";

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return new Guid(hash.AsSpan(0, 16));
    }

    /// <summary>
    /// Creates a compact, non-deterministic identifier without hyphens.
    /// </summary>
    public static string NewString() => Guid.NewGuid().ToString("N");
}
