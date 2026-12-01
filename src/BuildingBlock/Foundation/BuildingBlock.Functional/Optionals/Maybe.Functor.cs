namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Functor operations for Maybe: transform the contained value.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeFunctor<T> : IMaybe<T>
{
    /// <summary>
    /// Maps the value when present; returns Empty when absent.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">A function to transform the value.</param>
    /// <returns>A new Maybe with the mapped value if present; otherwise Empty.</returns>
    Maybe<TResult> Map<TResult>(Func<T, TResult> mapper);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Maps the value when present; returns Empty when absent.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">A function to transform the value.</param>
    /// <returns>A new Maybe with the mapped value if present; otherwise Empty.</returns>
    public Maybe<TResult> Map<TResult>(Func<T, TResult> mapper)
    {
        MaybeGuard.ParameterRequired(mapper, nameof(mapper));

        return HasValue
            ? Maybe<TResult>.FromNullable(mapper(Value))
            : Maybe<TResult>.Empty();
    }
}