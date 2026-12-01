namespace BuildingBlock.Functional.Results;

/// <summary>
/// Monadic join: collapses a nested <see cref="Result{T}"/> produced by a binder.
/// <c>Flatten</c> is <c>Bind(identity)</c>; it keeps chained results flat.
/// </summary>
public static class ResultFlattenExtensions
{
    /// <summary>
    /// Flattens a nested Result by one level.
    /// </summary>
    /// <typeparam name="T">The type of the inner value.</typeparam>
    /// <param name="nested">The nested result to flatten.</param>
    /// <returns>The inner result on outer success; otherwise the outer failure.</returns>
    public static Result<T> Flatten<T>(this Result<Result<T>> nested)
    {
        ResultGuard.ParameterRequired(nested, nameof(nested));

        return nested.IsSuccess
            ? nested.Value
            : Result<T>.Failure(nested.Errors);
    }

    /// <summary>
    /// Flattens a nested IResult by one level.
    /// </summary>
    /// <typeparam name="T">The type of the inner value.</typeparam>
    /// <param name="nested">The nested result to flatten.</param>
    /// <returns>The inner result on outer success; otherwise the outer failure.</returns>
    public static Result<T> Flatten<T>(this Result<IResult<T>> nested)
    {
        ResultGuard.ParameterRequired(nested, nameof(nested));

        return nested.IsSuccess
            ? Result<T>.From(nested.Value)
            : Result<T>.Failure(nested.Errors);
    }

    /// <summary>
    /// Alias of <see cref="Flatten{T}(Result{Result{T}})"/>.
    /// </summary>
    /// <typeparam name="T">The type of the inner value.</typeparam>
    /// <param name="nested">The nested result to flatten.</param>
    /// <returns>The inner result on outer success; otherwise the outer failure.</returns>
    public static Result<T> Join<T>(this Result<Result<T>> nested) => nested.Flatten();
}