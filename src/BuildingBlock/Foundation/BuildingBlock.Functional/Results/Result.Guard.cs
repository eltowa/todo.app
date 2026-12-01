using System.Diagnostics.CodeAnalysis;

namespace BuildingBlock.Functional.Results;

/// <summary>
/// Internal guard methods for Result operations that throw on invalid arguments.
/// </summary>
public static class ResultGuard
{
    #region Parameters

    /// <summary>
    /// Throws if a delegate parameter is null.
    /// </summary>
    /// <param name="parameter">The parameter to check.</param>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <exception cref="ArgumentNullException">Thrown when the parameter is null.</exception>
    public static void ParameterRequired(
        [NotNull] Delegate? parameter,
        string parameterName)
    {
        if (parameter is null)
        {
            throw new ArgumentNullException(
                parameterName,
                ResultConstant.Constraints.Parameter.Required.ToString());
        }
    }

    /// <summary>
    /// Throws if a reference type parameter is null.
    /// </summary>
    /// <typeparam name="T">The parameter type.</typeparam>
    /// <param name="value">The parameter to check.</param>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <exception cref="ArgumentNullException">Thrown when the parameter is null.</exception>
    public static void ParameterRequired<T>(
        [NotNull] T? value,
        string parameterName)
        where T : class
    {
        if (value is null)
        {
            throw new ArgumentNullException(
                parameterName,
                ResultConstant.Constraints.Parameter.Required.ToString());
        }
    }

    #endregion

    #region Errors

    /// <summary>
    /// Throws if an errors collection is null.
    /// </summary>
    /// <param name="errors">The errors collection to check.</param>
    /// <exception cref="ArgumentNullException">Thrown when the errors collection is null.</exception>
    public static void ErrorsRequired(IEnumerable<Error>? errors)
    {
        if (errors is null)
        {
            throw new ArgumentNullException(
                nameof(errors),
                ResultConstant.Constraints.Errors.Required.ToString());
        }
    }

    /// <summary>
    /// Throws if an errors collection is null or empty.
    /// </summary>
    /// <param name="errors">The errors collection to check.</param>
    /// <exception cref="ArgumentNullException">Thrown when the errors collection is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the errors collection is empty.</exception>
    public static void ErrorsNotEmpty(IEnumerable<Error>? errors)
    {
        ErrorsRequired(errors);

        if (!errors!.Any())
        {
            throw new ArgumentException(
                ResultConstant.Constraints.Errors.Empty.ToString(),
                nameof(errors));
        }
    }

    /// <summary>
    /// Throws if an errors collection is null, empty, or contains a default/null error.
    /// </summary>
    /// <param name="errors">The errors collection to check.</param>
    /// <exception cref="ArgumentNullException">Thrown when the errors collection is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the errors collection is empty or contains a default error.</exception>
    public static void ErrorsValid(IEnumerable<Error>? errors)
    {
        ErrorsNotEmpty(errors);

        if (errors!.Any(error => error.Equals(default(Error))))
        {
            throw new ArgumentException(
                ResultConstant.Constraints.Errors.ContainsNull.ToString(),
                nameof(errors));
        }
    }

    #endregion

    #region Value

    /// <summary>
    /// Throws if a result is a failure (value not accessible).
    /// </summary>
    /// <param name="isSuccess">Whether the result is successful.</param>
    /// <exception cref="InvalidOperationException">Thrown when the result is a failure.</exception>
    public static void ValueAccessible(bool isSuccess)
    {
        if (!isSuccess)
        {
            throw new InvalidOperationException(
                ResultConstant.Constraints.Value.Invalid.ToString());
        }
    }

    /// <summary>
    /// Ensures a result is successful and returns the value.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="isSuccess">Whether the result is successful.</param>
    /// <param name="value">The value to return.</param>
    /// <returns>The value if successful.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the result is a failure.</exception>
    public static T EnsureSuccess<T>(bool isSuccess, T value)
    {
        ValueAccessible(isSuccess);

        return value;
    }

    #endregion
}