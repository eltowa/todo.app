namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Monad bind operation for Maybe: chain a Maybe-returning function.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeBind<T> : IMaybe<T>
{
    /// <summary>
    /// Chains a Maybe-returning function; short-circuits when empty.
    /// </summary>
    /// <typeparam name="TResult">The type of the result value.</typeparam>
    /// <param name="binder">A function that takes the value and returns a Maybe.</param>
    /// <returns>The result of the binder if present; otherwise Empty.</returns>
    Maybe<TResult> Bind<TResult>(Func<T, Maybe<TResult>> binder);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Chains a Maybe-returning function; short-circuits when empty.
    /// </summary>
    /// <typeparam name="TResult">The type of the result value.</typeparam>
    /// <param name="binder">A function that takes the value and returns a Maybe.</param>
    /// <returns>The result of the binder if present; otherwise Empty.</returns>
    public Maybe<TResult> Bind<TResult>(Func<T, Maybe<TResult>> binder)
    {
        MaybeGuard.ParameterRequired(binder, nameof(binder));

        return HasValue
            ? binder(Value)
            : Maybe<TResult>.Empty();
    }
}