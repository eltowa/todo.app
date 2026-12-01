namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Internal guard methods for Maybe operations that throw on invalid arguments.
/// </summary>
public static class MaybeGuard
{
    #region Value

    /// <summary>
    /// Throws if a value is null.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">The name of the parameter (default: "value").</param>
    /// <exception cref="ArgumentNullException">Thrown when the value is null.</exception>
    public static void ValueRequired<T>(T value, string parameterName = "value")
    {
        if (value is null)
        {
            throw new ArgumentNullException(
                parameterName,
                MaybeConstant.Constraints.Value.Required.ToString());
        }
    }

    #endregion

    #region Parameter

    /// <summary>
    /// Throws if a delegate parameter is null.
    /// </summary>
    /// <param name="parameter">The parameter to check.</param>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <exception cref="ArgumentNullException">Thrown when the parameter is null.</exception>
    public static void ParameterRequired(Delegate? parameter, string parameterName)
    {
        if (parameter is null)
        {
            throw new ArgumentNullException(
                parameterName,
                MaybeConstant.Constraints.Parameter.Required.ToString());
        }
    }

    #endregion
}