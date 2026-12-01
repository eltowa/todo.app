namespace BuildingBlock.Functional.Results;

/// <summary>
/// Conditional validation of a successful value.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultValidation<T> : IResult<T>
{
    /// <summary>
    /// Validates the successful value using a predicate.
    /// </summary>
    /// <param name="predicate">A function that returns true if the value is valid.</param>
    /// <param name="error">The error to return when validation fails.</param>
    /// <returns>The original result on success or validation pass; otherwise a failure with the specified error.</returns>
    Result<T> Ensure(Func<T, bool> predicate, Error error);

    /// <summary>
    /// Validates the successful value using a predicate with an error factory.
    /// </summary>
    /// <param name="predicate">A function that returns true if the value is valid.</param>
    /// <param name="errorFactory">A function that creates an error from the invalid value.</param>
    /// <returns>The original result on success or validation pass; otherwise a failure with the created error.</returns>
    Result<T> Ensure(Func<T, bool> predicate, Func<T, Error> errorFactory);

    /// <summary>
    /// Asynchronously validates the successful value using an async predicate.
    /// </summary>
    /// <param name="predicate">An async function that returns true if the value is valid.</param>
    /// <param name="errorFactory">A function that creates an error from the invalid value.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous validation operation.</returns>
    ValueTask<Result<T>> EnsureAsync(
        Func<T, CancellationToken, ValueTask<bool>> predicate,
        Func<T, Error> errorFactory,
        CancellationToken cancellationToken = default);
}

public partial class Result<T>
{
    /// <summary>
    /// Validates the successful value using a predicate.
    /// </summary>
    /// <param name="predicate">A function that returns true if the value is valid.</param>
    /// <param name="error">The error to return when validation fails.</param>
    /// <returns>The original result on success or validation pass; otherwise a failure with the specified error.</returns>
    public Result<T> Ensure(Func<T, bool> predicate, Error error)
    {
        return Ensure(predicate, _ => error);
    }

    /// <summary>
    /// Validates the successful value using a predicate with an error factory.
    /// </summary>
    /// <param name="predicate">A function that returns true if the value is valid.</param>
    /// <param name="errorFactory">A function that creates an error from the invalid value.</param>
    /// <returns>The original result on success or validation pass; otherwise a failure with the created error.</returns>
    public Result<T> Ensure(Func<T, bool> predicate, Func<T, Error> errorFactory)
    {
        ResultGuard.ParameterRequired(predicate, nameof(predicate));
        ResultGuard.ParameterRequired(errorFactory, nameof(errorFactory));

        if (IsFailure)
            return this;

        if (predicate(Value))
            return this;

        return Failure(errorFactory(Value));
    }

    /// <summary>
    /// Asynchronously validates the successful value using an async predicate.
    /// </summary>
    /// <param name="predicate">An async function that returns true if the value is valid.</param>
    /// <param name="errorFactory">A function that creates an error from the invalid value.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous validation operation.</returns>
    public async ValueTask<Result<T>> EnsureAsync(
        Func<T, CancellationToken, ValueTask<bool>> predicate,
        Func<T, Error> errorFactory,
        CancellationToken cancellationToken = default)
    {
        ResultGuard.ParameterRequired(predicate, nameof(predicate));
        ResultGuard.ParameterRequired(errorFactory, nameof(errorFactory));
        cancellationToken.ThrowIfCancellationRequested();

        if (IsFailure)
            return this;

        var isValid = await predicate(Value, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();

        return isValid
            ? this
            : Failure(errorFactory(Value));
    }
}