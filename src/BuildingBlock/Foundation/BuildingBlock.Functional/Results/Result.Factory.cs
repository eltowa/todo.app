namespace BuildingBlock.Functional.Results;

/// <summary>
/// Static construction contract for a concrete result type.
/// </summary>
/// <typeparam name="TSelf">The concrete result type.</typeparam>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultFactory<TSelf, T>
    where TSelf : IResult<T>
{
    /// <summary>
    /// Creates a successful result with the specified value.
    /// </summary>
    /// <param name="value">The successful value.</param>
    /// <returns>A successful result.</returns>
    static abstract TSelf Success(T value);

    /// <summary>
    /// Creates a failed result with a single error.
    /// </summary>
    /// <param name="error">The error that caused the failure.</param>
    /// <returns>A failed result.</returns>
    static abstract TSelf Failure(Error error);

    /// <summary>
    /// Creates a failed result with multiple errors.
    /// </summary>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    static abstract TSelf Failure(params Error[] errors);

    /// <summary>
    /// Creates a failed result with a collection of errors.
    /// </summary>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    static abstract TSelf Failure(IEnumerable<Error> errors);
}

/// <summary>
/// Convenient non-generic factory methods for creating results.
/// </summary>
public static partial class Result
{
    /// <summary>
    /// Creates a successful result with no meaningful value (Unit).
    /// </summary>
    /// <returns>A successful result containing Unit.</returns>
    public static Result<Unit> Success() => Result<Unit>.Success(Unit.Value);

    /// <summary>
    /// Creates a successful result with the specified value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The successful value.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    /// <summary>
    /// Creates a failed result with a single error.
    /// </summary>
    /// <typeparam name="T">The type of the value (unused in failure case).</typeparam>
    /// <param name="error">The error that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure<T>(Error error) => Result<T>.Failure(error);

    /// <summary>
    /// Creates a failed result with multiple errors.
    /// </summary>
    /// <typeparam name="T">The type of the value (unused in failure case).</typeparam>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure<T>(params Error[] errors) => Result<T>.Failure(errors);

    /// <summary>
    /// Creates a failed result with a collection of errors.
    /// </summary>
    /// <typeparam name="T">The type of the value (unused in failure case).</typeparam>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure<T>(IEnumerable<Error> errors) => Result<T>.Failure(errors);
}

public partial class Result<T>
{
    /// <summary>
    /// Creates a successful result with the specified value.
    /// </summary>
    /// <param name="value">The successful value.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Success(T value) => new(value);

    /// <summary>
    /// Creates a failed result with a single error.
    /// </summary>
    /// <param name="error">The error that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure(Error error)
    {
        return new Result<T>(new[] { error });
    }

    /// <summary>
    /// Creates a failed result with multiple errors.
    /// </summary>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure(params Error[] errors)
    {
        ResultGuard.ErrorsRequired(errors);
        return new Result<T>(errors);
    }

    /// <summary>
    /// Creates a failed result with a collection of errors.
    /// </summary>
    /// <param name="errors">The errors that caused the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure(IEnumerable<Error> errors)
    {
        ResultGuard.ErrorsRequired(errors);
        return new Result<T>(errors);
    }

    /// <summary>
    /// Converts any <see cref="IResult{T}"/> into this concrete Result type.
    /// </summary>
    /// <param name="result">The result to convert.</param>
    /// <returns>A new Result instance with the same state and value/errors.</returns>
    public static Result<T> From(IResult<T> result)
    {
        ResultGuard.ParameterRequired(result, nameof(result));

        return result.IsSuccess
            ? Success(result.Value)
            : Failure(result.Errors);
    }

    /// <summary>
    /// Implicitly converts a value to a successful result.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns>A successful result containing the value.</returns>
    public static implicit operator Result<T>(T value)
        => Success(value);

    /// <summary>
    /// Implicitly converts an error to a failed result.
    /// </summary>
    /// <param name="error">The error to convert.</param>
    /// <returns>A failed result containing the error.</returns>
    public static implicit operator Result<T>(Error error)
        => Failure(error);

    /// <summary>
    /// Implicitly converts an array of errors to a failed result.
    /// </summary>
    /// <param name="errors">The errors to convert.</param>
    /// <returns>A failed result containing the errors.</returns>
    public static implicit operator Result<T>(Error[] errors)
        => Failure(errors);

    /// <summary>
    /// Implicitly converts a list of errors to a failed result.
    /// </summary>
    /// <param name="errors">The errors to convert.</param>
    /// <returns>A failed result containing the errors.</returns>
    public static implicit operator Result<T>(List<Error> errors)
        => Failure(errors);
}