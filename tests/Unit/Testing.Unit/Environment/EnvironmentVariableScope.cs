namespace Testing.Unit.Environment;

/// <summary>
/// Temporarily sets an environment variable and restores its previous value when disposed.
/// </summary>
/// <remarks>
/// Environment variables are process-wide. Tests that modify them should not run
/// concurrently with other tests that read or modify the same variables.
/// </remarks>
public sealed class EnvironmentVariableScope : IDisposable
{
    private readonly string _name;
    private readonly string? _originalValue;
    private int _disposed;

    /// <summary>
    /// Sets an environment variable for the lifetime of this scope.
    /// Supply null to remove the variable temporarily.
    /// </summary>
    public EnvironmentVariableScope(string name, string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _name = name;
        _originalValue = System.Environment.GetEnvironmentVariable(name);
        System.Environment.SetEnvironmentVariable(name, value);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        System.Environment.SetEnvironmentVariable(_name, _originalValue);
    }
}
