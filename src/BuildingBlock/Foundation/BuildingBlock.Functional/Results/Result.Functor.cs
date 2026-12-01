namespace BuildingBlock.Functional.Results;

/// <summary>
/// Functor operations: transform a successful value.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultFunctor<T> : IResult<T>
{
    /// <summary>
    /// Maps the successful value using the provided function.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">A function to transform the successful value.</param>
    /// <returns>A new result with the mapped value on success; otherwise the original failure.</returns>
    Result<TResult> Map<TResult>(Func<T, TResult> mapper);

    /// <summary>
    /// Asynchronously maps the successful value using the provided async function.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">An async function to transform the successful value.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous map operation.</returns>
    ValueTask<Result<TResult>> MapAsync<TResult>(
        Func<T, CancellationToken, ValueTask<TResult>> mapper,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Maps the successful value; failures pass through unchanged.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">A function to transform the successful value.</param>
    /// <returns>A new result with the mapped value on success; otherwise the original failure.</returns>
    public Result<TResult> Map<TResult>(Func<T, TResult> mapper)
    {
        ResultGuard.ParameterRequired(mapper, nameof(mapper));

        return IsFailure
            ? Result<TResult>.Failure(Errors)
            : Result<TResult>.Success(mapper(Value));
    }

    /// <summary>
    /// Asynchronously maps the successful value; failures pass through unchanged.
    /// </summary>
    /// <typeparam name="TResult">The type of the mapped value.</typeparam>
    /// <param name="mapper">An async function to transform the successful value.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous map operation.</returns>
    public async ValueTask<Result<TResult>> MapAsync<TResult>(
        Func<T, CancellationToken, ValueTask<TResult>> mapper,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(mapper, nameof(mapper));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsFailure)
            return Result<TResult>.Failure(Errors);

        var mapped = await mapper(Value, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return Result<TResult>.Success(mapped);
    }
}