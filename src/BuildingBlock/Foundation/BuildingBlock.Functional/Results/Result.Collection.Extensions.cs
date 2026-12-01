namespace BuildingBlock.Functional.Results;

/// <summary>
/// Extension syntax for collection-level Result operations.
/// </summary>
public static class ResultCollectionExtensions
{
    private static readonly ResultCollection Collection = new();

    /// <summary>
    /// Sequences a collection of results into a single result containing a list of values, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the values in the results.</typeparam>
    /// <param name="results">The results to sequence.</param>
    /// <returns>A successful result with the list of values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public static Result<IReadOnlyList<T>> Sequence<T>(
        this IEnumerable<IResult<T>> results)
        => Collection.Sequence(results);

    /// <summary>
    /// Maps each element in a source collection to a result and sequences them, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source collection.</typeparam>
    /// <typeparam name="TResult">The type of the values in the resulting collection.</typeparam>
    /// <param name="source">The source collection to traverse.</param>
    /// <param name="mapper">A function that maps each element to a result.</param>
    /// <returns>A successful result with the list of mapped values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public static Result<IReadOnlyList<TResult>> Traverse<T, TResult>(
        this IEnumerable<T> source,
        Func<T, IResult<TResult>> mapper)
        => Collection.Traverse(source, mapper);

    /// <summary>
    /// Combines multiple results into a single result, accumulating all errors.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>A successful unit result if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public static Result<Unit> CombineResults(this IEnumerable<IResult> results)
        => Collection.Combine(results);

    /// <summary>
    /// Combines multiple results into a single result, accumulating all errors (params overload).
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>A successful unit result if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public static Result<Unit> CombineResults(params IResult[] results)
    {
        ResultGuard.ParameterRequired(results, nameof(results));
        return Collection.Combine(results);
    }
}