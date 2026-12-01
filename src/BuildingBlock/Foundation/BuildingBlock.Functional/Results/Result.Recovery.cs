namespace BuildingBlock.Functional.Results;

/// <summary>
/// Recovers a failed result either with a value or another result.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultRecovery<T> : IResult<T>
{
    /// <summary>
    /// Recovers a failed result by providing a value computed from the errors.
    /// </summary>
    /// <param name="recovery">A function that computes a value from the errors.</param>
    /// <returns>The original result on success; otherwise a successful result with the recovered value.</returns>
    Result<T> Recover(Func<IReadOnlyList<Error>, T> recovery);

    /// <summary>
    /// Recovers a failed result by providing another result computed from the errors.
    /// </summary>
    /// <param name="recovery">A function that computes a result from the errors.</param>
    /// <returns>The original result on success; otherwise the recovered result.</returns>
    Result<T> RecoverWith(Func<IReadOnlyList<Error>, IResult<T>> recovery);

    /// <summary>
    /// Asynchronously recovers a failed result by providing a value computed from the errors.
    /// </summary>
    /// <param name="recovery">An async function that computes a value from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous recovery operation.</returns>
    ValueTask<Result<T>> RecoverAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<T>> recovery,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously recovers a failed result by providing another result computed from the errors.
    /// </summary>
    /// <param name="recovery">An async function that computes a result from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous recovery operation.</returns>
    ValueTask<Result<T>> RecoverWithAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<IResult<T>>> recovery,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Recovers a failed result by providing a value computed from the errors.
    /// </summary>
    /// <param name="recovery">A function that computes a value from the errors.</param>
    /// <returns>The original result on success; otherwise a successful result with the recovered value.</returns>
    public Result<T> Recover(Func<IReadOnlyList<Error>, T> recovery)
    {
        ResultGuard.ParameterRequired(recovery, nameof(recovery));

        return IsSuccess
            ? this
            : Success(recovery(Errors));
    }

    /// <summary>
    /// Recovers a failed result by providing another result computed from the errors.
    /// </summary>
    /// <param name="recovery">A function that computes a result from the errors.</param>
    /// <returns>The original result on success; otherwise the recovered result.</returns>
    public Result<T> RecoverWith(Func<IReadOnlyList<Error>, IResult<T>> recovery)
    {
        ResultGuard.ParameterRequired(recovery, nameof(recovery));

        return IsSuccess
            ? this
            : From(recovery(Errors));
    }

    /// <summary>
    /// Asynchronously recovers a failed result by providing a value computed from the errors.
    /// </summary>
    /// <param name="recovery">An async function that computes a value from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous recovery operation.</returns>
    public async ValueTask<Result<T>> RecoverAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<T>> recovery,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(recovery, nameof(recovery));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsSuccess)
            return this;

        var recovered = await recovery(Errors, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return Success(recovered);
    }

    /// <summary>
    /// Asynchronously recovers a failed result by providing another result computed from the errors.
    /// </summary>
    /// <param name="recovery">An async function that computes a result from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous recovery operation.</returns>
    public async ValueTask<Result<T>> RecoverWithAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<IResult<T>>> recovery,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(recovery, nameof(recovery));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsSuccess)
            return this;

        var recovered = await recovery(Errors, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return From(recovered);
    }
}