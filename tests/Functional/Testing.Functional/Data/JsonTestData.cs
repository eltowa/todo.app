using Testing.Functional.Http;

namespace Testing.Functional.Data;

/// <summary>Loads JSON test data from a directory, commonly TestData under the test output folder.</summary>
public sealed class JsonTestData
{
    private readonly string _rootDirectory;

    public JsonTestData(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);
        _rootDirectory = Path.GetFullPath(rootDirectory);
    }

    public static JsonTestData FromTestDataDirectory(string directoryName = "TestData")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directoryName);
        return new JsonTestData(Path.Combine(AppContext.BaseDirectory, directoryName));
    }

    public async Task<T?> ReadAsync<T>(
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(relativePath);
        await using var stream = File.OpenRead(path);

        return await JsonSerializer.DeserializeAsync<T>(
            stream,
            FunctionalJson.Options,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<string> ReadTextAsync(
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(relativePath);
        return await File.ReadAllTextAsync(path, cancellationToken)
            .ConfigureAwait(false);
    }

    private string ResolvePath(string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);

        var fullPath = Path.GetFullPath(Path.Combine(_rootDirectory, relativePath));
        var rootWithSeparator = _rootDirectory.EndsWith(Path.DirectorySeparatorChar)
            ? _rootDirectory
            : _rootDirectory + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(fullPath, _rootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "The requested test-data path must remain inside the configured root directory.",
                nameof(relativePath));
        }

        return fullPath;
    }
}
