namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Pattern matching for Maybe: consume both present and absent states.
/// </summary>
/// <typeparam name="T">The type of the optional value.</typeparam>
public interface IMaybeMatch<T> : IMaybe<T>
{
    /// <summary>
    /// Projects whichever state is present.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="some">The function to apply when a value is present.</param>
    /// <param name="none">The function to apply when empty.</param>
    /// <returns>The projected value.</returns>
    TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none);
}

public readonly partial record struct Maybe<T>
{
    /// <summary>
    /// Projects whichever state is present.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="some">The function to apply when a value is present.</param>
    /// <param name="none">The function to apply when empty.</param>
    /// <returns>The projected value.</returns>
    public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none)
    {
        MaybeGuard.ParameterRequired(some, nameof(some));
        MaybeGuard.ParameterRequired(none, nameof(none));

        return HasValue ? some(Value) : none();
    }
}