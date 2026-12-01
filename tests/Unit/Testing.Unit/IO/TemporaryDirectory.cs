namespace Testing.Unit.IO;

/// <summary>
/// Creates a temporary directory and deletes it when disposed.
/// </summary>
public sealed class TemporaryDirectory : IDisposable, IAsyncDisposable
{
    private int _disposed;

    /// <summary>
    /// Creates a uniquely named directory beneath the system temporary directory.
    /// </summary>
    /// <param name="prefix">Optional directory-name prefix.</param>
    public TemporaryDirectory(string prefix = "testing-unit-")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);

        var safePrefix = string.Concat(
            prefix.Select(character =>
                System.IO.Path.GetInvalidFileNameChars().Contains(character) ? '-' : character));

        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            $"{safePrefix}{Guid.NewGuid():N}");

        Directory.CreateDirectory(Path);
    }

    /// <summary>
    /// Gets the full path to the temporary directory.
    /// </summary>
    public string Path { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (Directory.Exists(Path))
        {
            Directory.Delete(Path, recursive: true);
        }
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
