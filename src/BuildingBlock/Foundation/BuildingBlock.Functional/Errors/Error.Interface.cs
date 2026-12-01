namespace BuildingBlock.Functional.Errors;

/// <summary>
/// Represents an error with type, code, message, and metadata.
/// </summary>
public interface IError : IHasMetadata<DefaultMetadata>
{
    /// <summary>
    /// Gets the classification of the error.
    /// </summary>
    ErrorType Type { get; }

    /// <summary>
    /// Gets the machine-readable error code.
    /// </summary>
    string Code { get; }

    /// <summary>
    /// Gets the human-readable error message.
    /// </summary>
    string Message { get; }
}