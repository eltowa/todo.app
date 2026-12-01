namespace BuildingBlock.Functional.Results;

/// <summary>
/// Represents successful completion when no meaningful value is returned.
/// Equivalent to <c>void</c> in functional composition.
/// </summary>
public readonly record struct Unit
{
    /// <summary>
    /// Gets the singleton instance of Unit.
    /// </summary>
    public static Unit Value => default;
}