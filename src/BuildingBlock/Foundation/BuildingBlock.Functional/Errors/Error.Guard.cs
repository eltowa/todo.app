namespace BuildingBlock.Functional.Errors;

/// <summary>
/// Validation guards for error construction.
/// </summary>
public static class ErrorGuard
{
    #region Helper Methods

    /// <summary>
    /// Formats an error message with code and message.
    /// </summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The error message.</param>
    /// <returns>A formatted error string.</returns>
    public static string ErrorMessage(string code, string message)
        => $"{code}: {message}";

    #endregion

    #region Code

    /// <summary>
    /// Validates that an error code is not null or whitespace.
    /// </summary>
    /// <param name="code">The code to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the code is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the code is whitespace.</exception>
    public static void CodeRequired(string code)
    {
        var message = ErrorMessage(
            ErrorConstant.Constraints.Code.Required.Code,
            ErrorConstant.Constraints.Code.Required.Message);

        if (code is null)
            throw new ArgumentNullException(nameof(code), message);

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(message, nameof(code));
    }

    /// <summary>
    /// Validates that an error code does not exceed the maximum length.
    /// </summary>
    /// <param name="code">The code to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the code exceeds the maximum length.</exception>
    public static void CodeMaxLength(string code)
    {
        if (!string.IsNullOrWhiteSpace(code) && code.Length > ErrorConstant.Constraints.Code.MaxLength.Value)
            throw new ArgumentException(ErrorMessage(
                    ErrorConstant.Constraints.Code.MaxLength.Code,
                    ErrorConstant.Constraints.Code.MaxLength.Message));
    }

    /// <summary>
    /// Validates that an error code matches the required pattern.
    /// </summary>
    /// <param name="code">The code to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the code does not match the pattern.</exception>
    public static void CodePattern(string code)
    {
        if (!string.IsNullOrWhiteSpace(code) &&
            !ErrorConstant.Constraints.Code.Pattern.Regex.IsMatch(code))
            throw new ArgumentException(ErrorMessage(
                    ErrorConstant.Constraints.Code.Pattern.Code,
                    ErrorConstant.Constraints.Code.Pattern.Message));
    }

    /// <summary>
    /// Validates an error code (required, max length, pattern).
    /// </summary>
    /// <param name="code">The code to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the code is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the code is invalid.</exception>
    public static void CodeValid(string code)
    {
        CodeRequired(code);
        CodeMaxLength(code);
        CodePattern(code);
    }

    #endregion

    #region Message

    /// <summary>
    /// Validates that an error message is not null or whitespace.
    /// </summary>
    /// <param name="message">The message to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the message is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the message is whitespace.</exception>
    public static void MessageRequired(string message)
    {
        var error = ErrorMessage(
            ErrorConstant.Constraints.Message.Required.Code,
            ErrorConstant.Constraints.Message.Required.Message);

        if (message is null)
            throw new ArgumentNullException(nameof(message), error);

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException(error, nameof(message));
    }

    /// <summary>
    /// Validates that an error message does not exceed the maximum length.
    /// </summary>
    /// <param name="message">The message to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the message exceeds the maximum length.</exception>
    public static void MessageMaxLength(string message)
    {
        if (!string.IsNullOrWhiteSpace(message) && message.Length > ErrorConstant.Constraints.Message.MaxLength.Value)
            throw new ArgumentException(ErrorMessage(
                    ErrorConstant.Constraints.Message.MaxLength.Code,
                    ErrorConstant.Constraints.Message.MaxLength.Message));
    }

    /// <summary>
    /// Validates an error message (required, max length).
    /// </summary>
    /// <param name="message">The message to validate.</param>
    /// <exception cref="ArgumentNullException">Thrown when the message is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the message is invalid.</exception>
    public static void MessageValid(string message)
    {
        MessageRequired(message);
        MessageMaxLength(message);
    }

    #endregion

    #region Type

    /// <summary>
    /// Validates that an error type value is not negative.
    /// </summary>
    /// <param name="type">The type value to validate.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the type value is negative.</exception>
    public static void TypeRequired(int type)
    {
        if (type < 0)
            throw new ArgumentOutOfRangeException(nameof(type), ErrorMessage(
                    ErrorConstant.Constraints.Type.Required.Code,
                    ErrorConstant.Constraints.Type.Required.Message));
    }

    /// <summary>
    /// Validates that an error type value is defined in the ErrorType enum.
    /// </summary>
    /// <param name="type">The type value to validate.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the type value is not defined.</exception>
    public static void TypeOutOfRange(int type)
    {
        if (!Enum.IsDefined(typeof(ErrorType), type))
            throw new ArgumentOutOfRangeException(nameof(type), ErrorMessage(
                    ErrorConstant.Constraints.Type.OutOfRange.Code,
                    ErrorConstant.Constraints.Type.OutOfRange.Message));
    }

    /// <summary>
    /// Validates an error type (required, defined in enum).
    /// </summary>
    /// <param name="type">The type value to validate.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the type value is invalid.</exception>
    public static void TypeValid(int type)
    {
        TypeRequired(type);
        TypeOutOfRange(type);
    }

    #endregion
}