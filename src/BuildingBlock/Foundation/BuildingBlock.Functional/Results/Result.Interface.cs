namespace BuildingBlock.Functional.Results;

/// <summary>
/// Non-generic success/failure state of a computation.
/// </summary>
public interface IResult
{
    /// <summary>
    /// Gets a value indicating whether the operation completed successfully.
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the collection of errors when the operation failed.
    /// Empty on success; contains one or more errors on failure.
    /// </summary>
    IReadOnlyList<Error> Errors { get; }
}

/// <summary>
/// A result that carries a value when successful.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResult<out T> : IResult
{
    /// <summary>
    /// Gets the successful value.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a failure and has no value.</exception>
    /// <returns>The successful value.</returns>
    T Value { get; }
}

/// <summary>
/// Convenient aggregate contract for a full-featured Result value.
/// The mathematical Monad core is Pure/Success plus Bind; the other inherited
/// interfaces provide additional Result capabilities.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultMonad<T> :
    IResultFunctor<T>,
    IResultApplicative<T>,
    IResultBind<T>,
    IResultValidation<T>,
    IResultTap<T>,
    IResultMatch<T>,
    IResultRecovery<T>,
    IResultAlternative<T>,
    IResultRailway<T>,
    IResultErrorMapping<T>
{
}