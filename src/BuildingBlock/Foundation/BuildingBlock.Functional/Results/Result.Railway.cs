namespace BuildingBlock.Functional.Results;

/// <summary>
/// Railway-oriented naming for the two tracks. <c>Then</c> continues the success
/// track (alias of <c>Bind</c>); <c>OnSuccess</c>/<c>OnFailure</c> run a side
/// effect on the matching track (aliases of <c>Tap</c>/<c>TapError</c>).
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultRailway<T> : IResult<T>
{
    /// <summary>
    /// Continues the success track by chaining a result-producing function (alias of Bind).
    /// </summary>
    /// <typeparam name="TResult">The type of the next result's value.</typeparam>
    /// <param name="next">A function that takes the successful value and returns the next result.</param>
    /// <returns>The next result on success; otherwise this failure result.</returns>
    Result<TResult> Then<TResult>(Func<T, IResult<TResult>> next);

    /// <summary>
    /// Asynchronously continues the success track by chaining a result-producing function.
    /// </summary>
    /// <typeparam name="TResult">The type of the next result's value.</typeparam>
    /// <param name="next">An async function that takes the successful value and returns the next result.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous then operation.</returns>
    ValueTask<Result<TResult>> ThenAsync<TResult>(
        Func<T, CancellationToken, ValueTask<IResult<TResult>>> next,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a side effect on the success track (alias of Tap).
    /// </summary>
    /// <param name="action">The action to run on success.</param>
    /// <returns>The original result unchanged.</returns>
    Result<T> OnSuccess(Action<T> action);

    /// <summary>
    /// Asynchronously runs a side effect on the success track.
    /// </summary>
    /// <param name="action">The async action to run on success.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous on-success operation.</returns>
    ValueTask<Result<T>> OnSuccessAsync(
        Func<T, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a side effect on the failure track (alias of TapError).
    /// </summary>
    /// <param name="action">The action to run on failure.</param>
    /// <returns>The original result unchanged.</returns>
    Result<T> OnFailure(Action<IReadOnlyList<Error>> action);

    /// <summary>
    /// Asynchronously runs a side effect on the failure track.
    /// </summary>
    /// <param name="action">The async action to run on failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous on-failure operation.</returns>
    ValueTask<Result<T>> OnFailureAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Continues the success track by chaining a result-producing function (alias of Bind).
    /// </summary>
    /// <typeparam name="TResult">The type of the next result's value.</typeparam>
    /// <param name="next">A function that takes the successful value and returns the next result.</param>
    /// <returns>The next result on success; otherwise this failure result.</returns>
    public Result<TResult> Then<TResult>(Func<T, IResult<TResult>> next) => Bind(next);

    /// <summary>
    /// Asynchronously continues the success track by chaining a result-producing function.
    /// </summary>
    /// <typeparam name="TResult">The type of the next result's value.</typeparam>
    /// <param name="next">An async function that takes the successful value and returns the next result.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous then operation.</returns>
    public ValueTask<Result<TResult>> ThenAsync<TResult>(
        Func<T, CancellationToken, ValueTask<IResult<TResult>>> next,
        CancellationToken cancellationToken = default) => BindAsync(next, cancellationToken);

    /// <summary>
    /// Runs a side effect on the success track (alias of Tap).
    /// </summary>
    /// <param name="action">The action to run on success.</param>
    /// <returns>The original result unchanged.</returns>
    public Result<T> OnSuccess(Action<T> action) => Tap(action);

    /// <summary>
    /// Asynchronously runs a side effect on the success track.
    /// </summary>
    /// <param name="action">The async action to run on success.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous on-success operation.</returns>
    public ValueTask<Result<T>> OnSuccessAsync(
        Func<T, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default) => TapAsync(action, cancellationToken);

    /// <summary>
    /// Runs a side effect on the failure track (alias of TapError).
    /// </summary>
    /// <param name="action">The action to run on failure.</param>
    /// <returns>The original result unchanged.</returns>
    public Result<T> OnFailure(Action<IReadOnlyList<Error>> action) => TapError(action);

    /// <summary>
    /// Asynchronously runs a side effect on the failure track.
    /// </summary>
    /// <param name="action">The async action to run on failure.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous on-failure operation.</returns>
    public ValueTask<Result<T>> OnFailureAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken = default) => TapErrorAsync(action, cancellationToken);
}