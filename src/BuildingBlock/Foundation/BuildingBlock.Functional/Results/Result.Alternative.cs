namespace BuildingBlock.Functional.Results;

/// <summary>
/// Alternative (monadic choice): returns this result when successful, otherwise
/// evaluates a fallback. This is the fail-fast counterpart of <c>Apply</c>,
/// which accumulates errors instead of choosing the first success.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultAlternative<T> : IResult<T>
{
    /// <summary>
    /// Returns this result on success, otherwise the fallback result.
    /// </summary>
    /// <param name="fallback">The fallback result to use on failure.</param>
    /// <returns>This result on success; otherwise the fallback result.</returns>
    Result<T> OrElse(IResult<T> fallback);

    /// <summary>
    /// Returns this result on success, otherwise builds a fallback from the errors.
    /// </summary>
    /// <param name="fallback">A function that creates a fallback result from the errors.</param>
    /// <returns>This result on success; otherwise the fallback result.</returns>
    Result<T> OrElse(Func<IReadOnlyList<Error>, IResult<T>> fallback);

    /// <summary>
    /// Asynchronously returns this result on success, otherwise builds a fallback from the errors.
    /// </summary>
    /// <param name="fallback">An async function that creates a fallback result from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous alternative operation.</returns>
    ValueTask<Result<T>> OrElseAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<IResult<T>>> fallback,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Returns this result on success, otherwise the fallback result.
    /// </summary>
    /// <param name="fallback">The fallback result to use on failure.</param>
    /// <returns>This result on success; otherwise the fallback result.</returns>
    public Result<T> OrElse(IResult<T> fallback)
    {
        ResultGuard.ParameterRequired(fallback, nameof(fallback));

        return IsSuccess
            ? this
            : From(fallback);
    }

    /// <summary>
    /// Returns this result on success, otherwise builds a fallback from the errors.
    /// </summary>
    /// <param name="fallback">A function that creates a fallback result from the errors.</param>
    /// <returns>This result on success; otherwise the fallback result.</returns>
    public Result<T> OrElse(Func<IReadOnlyList<Error>, IResult<T>> fallback)
    {
        ResultGuard.ParameterRequired(fallback, nameof(fallback));

        return IsSuccess
            ? this
            : From(fallback(Errors));
    }

    /// <summary>
    /// Asynchronously returns this result on success, otherwise builds a fallback from the errors.
    /// </summary>
    /// <param name="fallback">An async function that creates a fallback result from the errors.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous alternative operation.</returns>
    public async ValueTask<Result<T>> OrElseAsync(
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<IResult<T>>> fallback,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(fallback, nameof(fallback));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsSuccess)
            return this;

        var next = await fallback(Errors, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return From(next);
    }
}