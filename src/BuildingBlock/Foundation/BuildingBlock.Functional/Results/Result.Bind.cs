namespace BuildingBlock.Functional.Results;

/// <summary>
/// Monad bind/flatMap operation: chain a result-producing function.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultBind<T> : IResult<T>
{
    /// <summary>
    /// Chains a result-producing function. This is fail-fast: the binder is not
    /// invoked when this result is already a failure.
    /// </summary>
    /// <typeparam name="TResult">The type of the result from the binder function.</typeparam>
    /// <param name="binder">A function that takes the successful value and returns a new result.</param>
    /// <returns>The result from the binder function on success; otherwise this failure result.</returns>
    Result<TResult> Bind<TResult>(Func<T, IResult<TResult>> binder);

    /// <summary>
    /// Asynchronously chains a result-producing function.
    /// </summary>
    /// <typeparam name="TResult">The type of the result from the binder function.</typeparam>
    /// <param name="binder">An async function that takes the successful value and cancellation token, returning a new result.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous bind operation.</returns>
    ValueTask<Result<TResult>> BindAsync<TResult>(
        Func<T, CancellationToken, ValueTask<IResult<TResult>>> binder,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Chains a result-producing function. This is fail-fast: the binder is not
    /// invoked when this result is already a failure.
    /// </summary>
    /// <typeparam name="TResult">The type of the result from the binder function.</typeparam>
    /// <param name="binder">A function that takes the successful value and returns a new result.</param>
    /// <returns>The result from the binder function on success; otherwise this failure result.</returns>
    public Result<TResult> Bind<TResult>(Func<T, IResult<TResult>> binder)
    {
        ResultGuard.ParameterRequired(binder, nameof(binder));

        if (IsFailure)
            return Result<TResult>.Failure(Errors);

        return Result<TResult>.From(binder(Value));
    }

    /// <summary>
    /// Asynchronously chains a result-producing function.
    /// </summary>
    /// <typeparam name="TResult">The type of the result from the binder function.</typeparam>
    /// <param name="binder">An async function that takes the successful value and cancellation token, returning a new result.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous bind operation.</returns>
    public async ValueTask<Result<TResult>> BindAsync<TResult>(
        Func<T, CancellationToken, ValueTask<IResult<TResult>>> binder,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(binder, nameof(binder));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsFailure)
            return Result<TResult>.Failure(Errors);

        var next = await binder(Value, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return Result<TResult>.From(next);
    }
}