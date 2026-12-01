using System.Diagnostics.CodeAnalysis;

namespace BuildingBlock.Functional.Results;

/// <summary>
/// Terminal conversions: the boundary where a railway result becomes a plain
/// value, an exception, or a boolean. Call these at the edge of the application,
/// after every other step has stayed on the result path.
/// </summary>
public static class ResultTerminalExtensions
{
    #region OrThrow

    /// <summary>
    /// Returns the successful value, or throws the first failure error at the edge.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to unwrap.</param>
    /// <returns>The successful value.</returns>
    /// <exception cref="DomainException">Thrown when the result is a failure.</exception>
    public static T OrThrow<T>(this IResult<T> result)
    {
        ResultGuard.ParameterRequired(result, nameof(result));

        return result.IsSuccess
            ? result.Value
            : throw FirstError(result).ToException();
    }

    /// <summary>
    /// Returns the successful value, or throws an exception built from the first error.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to unwrap.</param>
    /// <param name="exceptionFactory">A function to create an exception from the first error.</param>
    /// <returns>The successful value.</returns>
    /// <exception cref="Exception">Thrown when the result is a failure, using the provided factory.</exception>
    public static T OrThrow<T>(this IResult<T> result, Func<Error, Exception> exceptionFactory)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(exceptionFactory, nameof(exceptionFactory));

        return result.IsSuccess
            ? result.Value
            : throw exceptionFactory(FirstError(result));
    }

    /// <summary>
    /// Returns the successful value, or throws an exception built from every failure error.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to unwrap.</param>
    /// <param name="exceptionFactory">A function to create an exception from all errors.</param>
    /// <returns>The successful value.</returns>
    /// <exception cref="Exception">Thrown when the result is a failure, using the provided factory.</exception>
    public static T OrThrow<T>(this IResult<T> result, Func<IReadOnlyList<Error>, Exception> exceptionFactory)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(exceptionFactory, nameof(exceptionFactory));

        return result.IsSuccess
            ? result.Value
            : throw exceptionFactory(result.Errors);
    }

    #endregion

    #region ValueOr

    /// <summary>
    /// Returns the successful value, or the supplied fallback value.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to unwrap.</param>
    /// <param name="fallback">The value to return on failure.</param>
    /// <returns>The successful value or the fallback.</returns>
    public static T ValueOr<T>(this IResult<T> result, T fallback)
    {
        ResultGuard.ParameterRequired(result, nameof(result));

        return result.IsSuccess
            ? result.Value
            : fallback;
    }

    /// <summary>
    /// Returns the successful value, or a fallback computed from the errors.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to unwrap.</param>
    /// <param name="fallback">A function to compute a fallback value from the errors.</param>
    /// <returns>The successful value or the computed fallback.</returns>
    public static T ValueOr<T>(this IResult<T> result, Func<IReadOnlyList<Error>, T> fallback)
    {
        ResultGuard.ParameterRequired(result, nameof(result));
        ResultGuard.ParameterRequired(fallback, nameof(fallback));

        return result.IsSuccess
            ? result.Value
            : fallback(result.Errors);
    }

    #endregion

    #region TryGetValue

    /// <summary>
    /// Probes the result without throwing: returns the value on success, otherwise the default value.
    /// </summary>
    /// <typeparam name="T">The type of the successful value.</typeparam>
    /// <param name="result">The result to probe.</param>
    /// <param name="value">The output parameter receiving the value on success.</param>
    /// <returns>True if the result is successful; otherwise false.</returns>
    public static bool TryGetValue<T>(this IResult<T> result, [MaybeNullWhen(false)] out T value)
    {
        ResultGuard.ParameterRequired(result, nameof(result));

        if (result.IsSuccess)
        {
            value = result.Value;
            return true;
        }

        value = default;
        return false;
    }

    #endregion

    #region ThrowIfFailure

    /// <summary>
    /// Throws the first failure error without unwrapping a value.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <exception cref="DomainException">Thrown when the result is a failure.</exception>
    public static void ThrowIfFailure(this IResult result)
    {
        ResultGuard.ParameterRequired(result, nameof(result));

        if (result.IsFailure)
            throw FirstError(result).ToException();
    }

    /// <summary>
    /// Throws an exception built from the first failure error.
    /// </summary>
    /// <param name="result">The result to check.</param>
    /// <param name="exceptionFactory">A function to create an exception from the first error.</param>
    /// <exception cref="Exception">Thrown when the result is a failure, using the provided factory.</exception>
    public static void ThrowIfFailure(this IResult result, Func<Error, Exception> exceptionFactory)
    {
        ResultGuard.ParameterRequired(result, nameof(result))   ;
        ResultGuard.ParameterRequired(exceptionFactory, nameof(exceptionFactory));

        if (result.IsFailure)
            throw exceptionFactory(FirstError(result));
    }

    #endregion

    private static Error FirstError(IResult result)
        => result.Errors.Count > 0
            ? result.Errors[0]
            : ResultConstant.Constraints.Errors.Empty;
}