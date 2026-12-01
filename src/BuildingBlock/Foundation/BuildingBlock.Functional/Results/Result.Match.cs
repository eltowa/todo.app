namespace BuildingBlock.Functional.Results;

/// <summary>
/// Consumes both possible states of a result.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultMatch<T> : IResult<T>
{
    /// <summary>
    /// Projects the result to a value by applying one of two functions.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="onSuccess">The function to apply when the result is successful.</param>
    /// <param name="onFailure">The function to apply when the result is a failure.</param>
    /// <returns>The projected value.</returns>
    TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<IReadOnlyList<Error>, TResult> onFailure);

    /// <summary>
    /// Performs an action for each possible state of the result.
    /// </summary>
    /// <param name="onSuccess">The action to perform when the result is successful.</param>
    /// <param name="onFailure">The action to perform when the result is a failure.</param>
    void Switch(
        Action<T> onSuccess,
        Action<IReadOnlyList<Error>> onFailure);

    /// <summary>
    /// Asynchronously projects the result to a value by applying one of two async functions.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="onSuccess">The async function to apply when the result is successful.</param>
    /// <param name="onFailure">The async function to apply when the result is a failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous match operation.</returns>
    ValueTask<TResult> MatchAsync<TResult>(
        Func<T, CancellationToken, ValueTask<TResult>> onSuccess,
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<TResult>> onFailure,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Projects the result to a value by applying one of two functions.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="onSuccess">The function to apply when the result is successful.</param>
    /// <param name="onFailure">The function to apply when the result is a failure.</param>
    /// <returns>The projected value.</returns>
    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<IReadOnlyList<Error>, TResult> onFailure)
    {
        ResultGuard.ParameterRequired(onSuccess, nameof(onSuccess));
        ResultGuard.ParameterRequired(onFailure, nameof(onFailure));

        return IsSuccess
            ? onSuccess(Value)
            : onFailure(Errors);
    }

    /// <summary>
    /// Performs an action for each possible state of the result.
    /// </summary>
    /// <param name="onSuccess">The action to perform when the result is successful.</param>
    /// <param name="onFailure">The action to perform when the result is a failure.</param>
    public void Switch(
        Action<T> onSuccess,
        Action<IReadOnlyList<Error>> onFailure)
    {
        ResultGuard.ParameterRequired(onSuccess, nameof(onSuccess));
        ResultGuard.ParameterRequired(onFailure, nameof(onFailure));

        if (IsSuccess)
            onSuccess(Value);
        else
            onFailure(Errors);
    }

    /// <summary>
    /// Asynchronously projects the result to a value by applying one of two async functions.
    /// </summary>
    /// <typeparam name="TResult">The type of the projected value.</typeparam>
    /// <param name="onSuccess">The async function to apply when the result is successful.</param>
    /// <param name="onFailure">The async function to apply when the result is a failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous match operation.</returns>
    public async ValueTask<TResult> MatchAsync<TResult>(
        Func<T, CancellationToken, ValueTask<TResult>> onSuccess,
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<TResult>> onFailure,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(onSuccess, nameof(onSuccess));
        ResultGuard.ParameterRequired(onFailure, nameof(onFailure));
        cancellationToken.ThrowIfCancellationRequested();

        var result = IsSuccess
            ? await onSuccess(Value, cancellationToken).ConfigureAwait(false)
            : await onFailure(Errors, cancellationToken).ConfigureAwait(false);

        cancellationToken.ThrowIfCancellationRequested();
        return result;
    }
}