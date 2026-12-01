namespace BuildingBlock.Functional.Errors;

/// <summary>
/// Exception type that wraps an <see cref="Error"/> for boundary scenarios where exceptions are required.
/// </summary>
public sealed class DomainException : Exception
{
    /// <summary>
    /// Gets the error that caused this exception.
    /// </summary>
    public Error Error { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class with the specified error.
    /// </summary>
    /// <param name="error">The error that caused this exception.</param>
    public DomainException(Error error)
        : base(error.ToString())
    {
        Error = error;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class with the specified error and inner exception.
    /// </summary>
    /// <param name="error">The error that caused this exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DomainException(Error error, Exception innerException)
        : base(error.ToString(), innerException)
    {
        Error = error;
    }
}