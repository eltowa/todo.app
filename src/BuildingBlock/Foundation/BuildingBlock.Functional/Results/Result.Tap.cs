namespace BuildingBlock.Functional.Results;

/// <summary>
/// Side-effect hooks that do not change the result state or value.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultTap<T> : IResult<T>
{
    /// <summary>
    /// Runs a side effect when the result is successful.
    /// </summary>
    /// <param name="action">The action to run on success.</param>
    /// <returns>The original result unchanged.</returns>
    Result<T> Tap(Action<T> action);

    /// <summary>
    /// Runs a side effect when the result is a failure.
    /// </summary>
    /// <param name="action">The action to run on failure.</param>
    /// <returns>The original result unchanged.</returns>
    Result<T> TapError(Action<IReadOnlyList<Error>> action);

    /// <summary>
    /// Asynchronously runs a side effect when the result is successful.
    /// </summary>
    /// <param name="action">The async action to run on success.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous tap operation.</returns>
    ValueTask<Result<T>> TapAsync(
        Func<T, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously runs a side effect when the result is a failure.
    /// </summary>
    /// <param name="action">The async action to run on failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous tap error operation.</returns>
    ValueTask<Result<T>> TapErrorAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Runs a side effect when the result is successful and returns the same result.
    /// </summary>
    /// <param name="action">The action to run on success.</param>
    /// <returns>The original result unchanged.</returns>
    public Result<T> Tap(Action<T> action)
    {
        ResultGuard.ParameterRequired(action, nameof(action));

        if (IsSuccess)
            action(Value);

        return this;
    }

    /// <summary>
    /// Runs a side effect when the result is a failure and returns the same result.
    /// </summary>
    /// <param name="action">The action to run on failure.</param>
    /// <returns>The original result unchanged.</returns>
    public Result<T> TapError(Action<IReadOnlyList<Error>> action)
    {
        ResultGuard.ParameterRequired(action, nameof(action));

        if (IsFailure)
            action(Errors);

        return this;
    }

    /// <summary>
    /// Asynchronously runs a side effect when the result is successful and returns the same result.
    /// </summary>
    /// <param name="action">The async action to run on success.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous tap operation.</returns>
    public async ValueTask<Result<T>> TapAsync(
        Func<T, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(action, nameof(action));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsSuccess)
        {
            await action(Value, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
        }

        return this;
    }

    /// <summary>
    /// Asynchronously runs a side effect when the result is a failure and returns the same result.
    /// </summary>
    /// <param name="action">The async action to run on failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous tap error operation.</returns>
    public async ValueTask<Result<T>> TapErrorAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(action, nameof(action));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsFailure)
        {
            await action(Errors, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
        }

        return this;
    }
}