namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Side-effect hook for Maybe: run an action when a value is present.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeTap<T> : IMaybe<T>
{
    /// <summary>
    /// Runs a side effect when a value is present and returns the same Maybe.
    /// </summary>
    /// <param name="action">The action to run on the value.</param>
    /// <returns>The original Maybe unchanged.</returns>
    Maybe<T> Tap(Action<T> action);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Runs a side effect when a value is present and returns the same Maybe.
    /// </summary>
    /// <param name="action">The action to run on the value.</param>
    /// <returns>The original Maybe unchanged.</returns>
    public Maybe<T> Tap(Action<T> action)
    {
        MaybeGuard.ParameterRequired(action, nameof(action));

        if (HasValue)
            action(Value);

        return this;
    }
}