namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Immutable optional value. The struct is partial so each functional concern
/// can be implemented in its own source file.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public readonly partial record struct Maybe<T> :
    IMaybeMonad<T>,
    IEnumerable<T>,
    IEquatable<Maybe<T>>
{
    #region Fields

    private readonly T? _value;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new Maybe with the specified value.
    /// </summary>
    /// <param name="value">The value to wrap.</param>
    private Maybe(T? value)
    {
        _value = value;
        HasValue = value is not null;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether the Maybe contains a value.
    /// </summary>
    public bool HasValue { get; }

    /// <summary>
    /// Gets a value indicating whether the Maybe is empty.
    /// </summary>
    public bool HasNoValue => !HasValue;

    /// <summary>
    /// Gets the contained value.
    /// </summary>
    /// <exception cref="DomainException">Thrown when the Maybe is empty.</exception>
    /// <returns>The contained value.</returns>
    public T Value
        => HasValue
            ? _value!
            : throw new DomainException(MaybeConstant.Constraints.Value.Required);

    #endregion

    #region Access

    /// <summary>
    /// Attempts to get the contained value.
    /// </summary>
    /// <param name="value">When this method returns, contains the value if present; otherwise the default value.</param>
    /// <returns>True if the Maybe contains a value; otherwise false.</returns>
    public bool TryGetValue(out T value)
    {
        value = HasValue ? Value : default!;
        return HasValue;
    }

    /// <summary>
    /// Gets the contained value or a default value if empty.
    /// </summary>
    /// <param name="defaultValue">The default value to return if empty.</param>
    /// <returns>The contained value or the default value.</returns>
    public T GetValueOrDefault(T defaultValue)
        => HasValue ? Value : defaultValue;

    /// <summary>
    /// Converts the optional into a result, using the supplied error when empty.
    /// </summary>
    /// <param name="error">The error to return when there is no value.</param>
    /// <returns>The value on success, or the supplied error on failure.</returns>
    public Result<T> ToResult(Error error)
        => HasValue ? Result.Success(Value) : Result.Failure<T>(error);

    /// <summary>
    /// Deconstructs the Maybe into its presence flag and value.
    /// </summary>
    /// <param name="hasValue">Receives true if the Maybe has a value.</param>
    /// <param name="value">Receives the value if present; otherwise the default value.</param>
    public void Deconstruct(out bool hasValue, out T value)
    {
        hasValue = HasValue;
        value = HasValue ? Value : default!;
    }

    #endregion

    #region IEnumerable

    /// <summary>
    /// Returns an enumerator that iterates through the Maybe.
    /// </summary>
    /// <returns>An enumerator that yields the value if present, otherwise empty.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        if (HasValue)
            yield return Value;
    }

    /// <summary>
    /// Returns an enumerator that iterates through the Maybe.
    /// </summary>
    /// <returns>An enumerator that yields the value if present, otherwise empty.</returns>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        => GetEnumerator();

    #endregion

    #region Formatting

    /// <summary>
    /// Returns a string representation of the Maybe.
    /// </summary>
    /// <returns>"Some(value)" if present; otherwise "None".</returns>
    public override string ToString()
        => HasValue ? $"Some({_value})" : "None";

    #endregion
}