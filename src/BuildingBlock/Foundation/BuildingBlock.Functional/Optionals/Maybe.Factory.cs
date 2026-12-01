namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Static construction contract for a concrete Maybe type.
/// </summary>
/// <typeparam name="TSelf">The concrete Maybe type.</typeparam>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeFactory<out TSelf, T>
    where TSelf : IMaybe<T>
{
    /// <summary>
    /// Creates a present value.
    /// </summary>
    /// <param name="value">The value to wrap.</param>
    /// <returns>A Maybe containing the value.</returns>
    static abstract TSelf Some(T value);

    /// <summary>
    /// Creates an empty Maybe.
    /// </summary>
    /// <returns>An empty Maybe.</returns>
    static abstract TSelf Empty();

    /// <summary>
    /// Creates a Maybe from a nullable value.
    /// </summary>
    /// <param name="value">The possibly null value.</param>
    /// <returns>A Maybe containing the value if not null; otherwise empty.</returns>
    static abstract TSelf FromNullable(T? value);
}

/// <summary>
/// Convenient non-generic factory methods for creating Maybes.
/// </summary>
public static class Maybe
{
    /// <summary>
    /// Creates a present value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to wrap.</param>
    /// <returns>A Maybe containing the value.</returns>
    public static Maybe<T> Some<T>(T value) => Maybe<T>.Some(value);

    /// <summary>
    /// Creates an empty Maybe.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <returns>An empty Maybe.</returns>
    public static Maybe<T> Empty<T>() => Maybe<T>.Empty();

    /// <summary>
    /// Creates a Maybe from a nullable value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The possibly null value.</param>
    /// <returns>A Maybe containing the value if not null; otherwise empty.</returns>
    public static Maybe<T> FromNullable<T>(T? value) => Maybe<T>.FromNullable(value);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Creates a present value. Use <see cref="Empty"/> or <see cref="FromNullable"/> for null.
    /// </summary>
    /// <param name="value">The value to wrap.</param>
    /// <returns>A Maybe containing the value.</returns>
    public static Maybe<T> Some(T value)
    {
        MaybeGuard.ValueRequired(value);
        return new(value);
    }

    /// <summary>
    /// Creates an empty Maybe.
    /// </summary>
    /// <returns>An empty Maybe.</returns>
    public static Maybe<T> Empty() => default;

    /// <summary>
    /// Creates a Maybe from a nullable value.
    /// </summary>
    /// <param name="value">The possibly null value.</param>
    /// <returns>A Maybe containing the value if not null; otherwise empty.</returns>
    public static Maybe<T> FromNullable(T? value)
        => value is null ? Empty() : Some(value);

    /// <summary>
    /// Implicitly converts a nullable value to a Maybe.
    /// </summary>
    /// <param name="value">The possibly null value.</param>
    /// <returns>A Maybe containing the value if not null; otherwise empty.</returns>
    public static implicit operator Maybe<T>(T? value)
        => FromNullable(value);
}