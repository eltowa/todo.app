namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// LINQ query-syntax support for Maybe.
/// </summary>
public static class MaybeLinqExtensions
{
    /// <summary>
    /// Projects the value when present (equivalent to Map).
    /// </summary>
    /// <typeparam name="T">The type of the optional value.</typeparam>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="source">The Maybe to project.</param>
    /// <param name="selector">A function to transform the value.</param>
    /// <returns>A new Maybe with the projected value if present; otherwise Empty.</returns>
    public static Maybe<TResult> Select<T, TResult>(
        this Maybe<T> source,
        Func<T, TResult> selector)
        => source.Map(selector);

    /// <summary>
    /// Chains a Maybe-returning function (equivalent to Bind).
    /// Enables the <c>SelectMany</c> clause in LINQ query syntax.
    /// </summary>
    /// <typeparam name="T">The type of the optional value.</typeparam>
    /// <typeparam name="TResult">The type of the result value.</typeparam>
    /// <param name="source">The Maybe to bind.</param>
    /// <param name="binder">A function that takes the value and returns a Maybe.</param>
    /// <returns>The result of the binder if present; otherwise Empty.</returns>
    public static Maybe<TResult> SelectMany<T, TResult>(
        this Maybe<T> source,
        Func<T, Maybe<TResult>> binder)
        => source.Bind(binder);

    /// <summary>
    /// Chains a Maybe-returning function and projects the result.
    /// Enables the full <c>SelectMany</c> clause in LINQ query syntax.
    /// </summary>
    /// <typeparam name="T">The type of the optional value.</typeparam>
    /// <typeparam name="TIntermediate">The type of the intermediate value.</typeparam>
    /// <typeparam name="TOutput">The type of the final projected value.</typeparam>
    /// <param name="source">The Maybe to bind.</param>
    /// <param name="binder">A function that takes the value and returns a Maybe.</param>
    /// <param name="projector">A function that projects the original and intermediate values.</param>
    /// <returns>A new Maybe with the projected value if present; otherwise Empty.</returns>
    public static Maybe<TOutput> SelectMany<T, TIntermediate, TOutput>(
        this Maybe<T> source,
        Func<T, Maybe<TIntermediate>> binder,
        Func<T, TIntermediate, TOutput> projector)
    {
        MaybeGuard.ParameterRequired(binder, nameof(binder));
        MaybeGuard.ParameterRequired(projector, nameof(projector));

        if (!source.HasValue)
            return Maybe<TOutput>.Empty();

        var value = source.Value;
        return binder(value).Map(intermediate => projector(value, intermediate));
    }

    /// <summary>
    /// Filters a present value with a predicate. Returns Empty when the predicate is not satisfied.
    /// </summary>
    /// <typeparam name="T">The type of the optional value.</typeparam>
    /// <param name="source">The Maybe to filter.</param>
    /// <param name="predicate">A function to test the value.</param>
    /// <returns>The original Maybe when present and predicate passes; otherwise Empty.</returns>
    public static Maybe<T> Where<T>(
        this Maybe<T> source,
        Func<T, bool> predicate)
    {
        MaybeGuard.ParameterRequired(predicate, nameof(predicate));

        return source.HasValue && predicate(source.Value)
            ? source
            : Maybe<T>.Empty();
    }
}