namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Presence state shared by every Maybe value.
/// </summary>
public interface IMaybe
{
    /// <summary>
    /// Gets a value indicating whether the Maybe contains a value.
    /// </summary>
    bool HasValue { get; }

    /// <summary>
    /// Gets a value indicating whether the Maybe is empty.
    /// </summary>
    bool HasNoValue => !HasValue;
}

/// <summary>
/// A value that may be present (<c>Some</c>) or absent (<c>None</c>).
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybe<T> : IMaybe
{
    /// <summary>
    /// Gets the contained value.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the Maybe is empty.</exception>
    /// <returns>The contained value.</returns>
    T Value { get; }

    /// <summary>
    /// Attempts to get the contained value.
    /// </summary>
    /// <param name="value">When this method returns, contains the value if present; otherwise the default value.</param>
    /// <returns>True if the Maybe contains a value; otherwise false.</returns>
    bool TryGetValue(out T value);

    /// <summary>
    /// Gets the contained value or a default value if empty.
    /// </summary>
    /// <param name="defaultValue">The default value to return if empty.</param>
    /// <returns>The contained value or the default value.</returns>
    T GetValueOrDefault(T defaultValue);

    /// <summary>
    /// Deconstructs the Maybe into its presence flag and value.
    /// </summary>
    /// <param name="hasValue">Receives true if the Maybe has a value.</param>
    /// <param name="value">Receives the value if present; otherwise the default value.</param>
    void Deconstruct(out bool hasValue, out T value);
}

/// <summary>
/// Full contract for a Maybe value. The mathematical Monad core is
/// <c>Some</c>/<c>Empty</c> plus <c>Bind</c>; the other interfaces add
/// Result-style conveniences.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeMonad<T> :
    IMaybe<T>,
    IMaybeFunctor<T>,
    IMaybeBind<T>,
    IMaybeTap<T>,
    IMaybeMatch<T>,
    IMaybeAlternative<T>
{
}