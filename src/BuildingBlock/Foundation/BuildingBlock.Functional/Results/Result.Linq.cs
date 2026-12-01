namespace BuildingBlock.Functional.Results;

/// <summary>
/// LINQ query-syntax support for Result.
/// </summary>
public static class ResultLinqExtensions
{
    /// <summary>
    /// Projects the successful value of a result (equivalent to Map).
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="result">The result to project.</param>
    /// <param name="selector">A function to transform the successful value.</param>
    /// <returns>A new result with the projected value on success; otherwise the original failure.</returns>
    public static Result<TResult> Select<T, TResult>(
        this Result<T> result,
        Func<T, TResult> selector)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        return result.Map(selector);
    }

    /// <summary>
    /// Filters a successful result with a predicate. Filtering a successful result with an
    /// unsatisfied predicate turns it into a failure using
    /// <see cref="ResultConstant.Constraints.Filter.Unsatisfied"/>.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to filter.</param>
    /// <param name="predicate">A function to test the successful value.</param>
    /// <returns>The original result on success and predicate pass; otherwise a failure.</returns>
    public static Result<T> Where<T>(this Result<T> result, Func<T, bool> predicate)
        => Where(result, predicate, ResultConstant.Constraints.Filter.Unsatisfied);

    /// <summary>
    /// Filters a successful result with a predicate using a custom error.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to filter.</param>
    /// <param name="predicate">A function to test the successful value.</param>
    /// <param name="error">The error to return when the predicate is not satisfied.</param>
    /// <returns>The original result on success and predicate pass; otherwise a failure with the specified error.</returns>
    public static Result<T> Where<T>(
        this Result<T> result,
        Func<T, bool> predicate,
        Error error)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(predicate, nameof(predicate));

        return result.Ensure(predicate, error);
    }

    /// <summary>
    /// Projects the successful value of a result using a binder function (equivalent to Bind).
    /// Enables the <c>SelectMany</c> clause in LINQ query syntax.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <typeparam name="TIntermediate">The type of the intermediate result's value.</typeparam>
    /// <typeparam name="TResult">The type of the final projected value.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="binder">A function that takes the successful value and returns an intermediate result.</param>
    /// <param name="projector">A function that projects the original and intermediate values to the final result.</param>
    /// <returns>The final projected result on success; otherwise the first failure encountered.</returns>
    public static Result<TResult> SelectMany<T, TIntermediate, TResult>(
        this Result<T> result,
        Func<T, IResult<TIntermediate>> binder,
        Func<T, TIntermediate, TResult> projector)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(binder, nameof(binder));
        ResultGuard.ParameterRequired(projector, nameof(projector));

        return result.Bind(value =>
            Result<TIntermediate>.From(binder(value))
                .Map(intermediate => projector(value, intermediate)));
    }
}