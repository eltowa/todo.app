namespace BuildingBlock.Functional.Results;

/// <summary>
/// Operations over collections of result values.
/// </summary>
public interface IResultCollection
{
    /// <summary>
    /// Combines multiple results into a single result, accumulating all errors.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>A successful unit result if all results succeed; otherwise a failure with all accumulated errors.</returns>
    Result<Unit> Combine(IEnumerable<IResult> results);

    /// <summary>
    /// Sequences a collection of results into a single result containing a list of values, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the values in the results.</typeparam>
    /// <param name="results">The results to sequence.</param>
    /// <returns>A successful result with the list of values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    Result<IReadOnlyList<T>> Sequence<T>(IEnumerable<IResult<T>> results);

    /// <summary>
    /// Maps each element in a source collection to a result and sequences them, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source collection.</typeparam>
    /// <typeparam name="TResult">The type of the values in the resulting collection.</typeparam>
    /// <param name="source">The source collection to traverse.</param>
    /// <param name="mapper">A function that maps each element to a result.</param>
    /// <returns>A successful result with the list of mapped values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    Result<IReadOnlyList<TResult>> Traverse<T, TResult>(
        IEnumerable<T> source,
        Func<T, IResult<TResult>> mapper);
}

/// <summary>
/// Collection-level Result operations. Sequence and Combine accumulate all
/// errors rather than short-circuiting at the first failed item.
/// </summary>
public sealed class ResultCollection : IResultCollection
{
    /// <summary>
    /// Combines multiple results into a single result, accumulating all errors.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>A successful unit result if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public Result<Unit> Combine(IEnumerable<IResult> results)
    {
        ResultGuard.ParameterRequired(results, nameof(results));

        var errors = new List<Error>();

        foreach (var result in results)
        {
            ResultGuard.ParameterRequired(result, nameof(result));

            if (result.IsFailure)
                errors.AddRange(result.Errors);
        }

        return errors.Count == 0
            ? Result<Unit>.Success(Unit.Value)
            : Result<Unit>.Failure(errors);
    }

    /// <summary>
    /// Sequences a collection of results into a single result containing a list of values, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the values in the results.</typeparam>
    /// <param name="results">The results to sequence.</param>
    /// <returns>A successful result with the list of values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public Result<IReadOnlyList<T>> Sequence<T>(IEnumerable<IResult<T>> results)
    {
        ResultGuard.ParameterRequired(results, nameof(results));

        var values = new List<T>();
        var errors = new List<Error>();

        foreach (var result in results)
        {
            ResultGuard.ParameterRequired(result, nameof(result));

            if (result.IsFailure)
                errors.AddRange(result.Errors);
            else
                values.Add(result.Value);
        }

        return errors.Count == 0
            ? Result<IReadOnlyList<T>>.Success(values.AsReadOnly())
            : Result<IReadOnlyList<T>>.Failure(errors);
    }

    /// <summary>
    /// Maps each element in a source collection to a result and sequences them, accumulating all errors.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source collection.</typeparam>
    /// <typeparam name="TResult">The type of the values in the resulting collection.</typeparam>
    /// <param name="source">The source collection to traverse.</param>
    /// <param name="mapper">A function that maps each element to a result.</param>
    /// <returns>A successful result with the list of mapped values if all results succeed; otherwise a failure with all accumulated errors.</returns>
    public Result<IReadOnlyList<TResult>> Traverse<T, TResult>(
        IEnumerable<T> source,
        Func<T, IResult<TResult>> mapper)
    {
        ResultGuard.ParameterRequired(source, nameof(source));
        ResultGuard.ParameterRequired(mapper, nameof(mapper));

        return Sequence(source.Select(mapper));
    }
}