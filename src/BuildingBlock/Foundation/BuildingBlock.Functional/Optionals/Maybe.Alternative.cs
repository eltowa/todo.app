namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Alternative (choice) operations for Maybe: return this value when present, otherwise a fallback.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeAlternative<T> : IMaybe<T>
{
    /// <summary>
    /// Returns this value when present, otherwise the alternative.
    /// </summary>
    /// <param name="alternative">The alternative Maybe to return when empty.</param>
    /// <returns>This Maybe when present; otherwise the alternative.</returns>
    Maybe<T> Or(Maybe<T> alternative);

    /// <summary>
    /// Returns this value when present, otherwise invokes the factory.
    /// </summary>
    /// <param name="alternativeFactory">A function that creates an alternative Maybe.</param>
    /// <returns>This Maybe when present; otherwise the result of the factory.</returns>
    Maybe<T> OrElse(Func<Maybe<T>> alternativeFactory);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Returns this value when present, otherwise the alternative.
    /// </summary>
    /// <param name="alternative">The alternative Maybe to return when empty.</param>
    /// <returns>This Maybe when present; otherwise the alternative.</returns>
    public Maybe<T> Or(Maybe<T> alternative)
        => HasValue ? this : alternative;

    /// <summary>
    /// Returns this value when present, otherwise invokes the factory.
    /// </summary>
    /// <param name="alternativeFactory">A function that creates an alternative Maybe.</param>
    /// <returns>This Maybe when present; otherwise the result of the factory.</returns>
    public Maybe<T> OrElse(Func<Maybe<T>> alternativeFactory)
    {
        MaybeGuard.ParameterRequired(alternativeFactory, nameof(alternativeFactory));

        return HasValue ? this : alternativeFactory();
    }
}