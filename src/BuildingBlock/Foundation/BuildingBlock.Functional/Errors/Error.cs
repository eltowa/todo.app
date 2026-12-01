namespace BuildingBlock.Functional.Errors;

/// <summary>
/// Immutable, validated error value. Identity is defined by
/// <see cref="Type"/>, <see cref="Code"/>, and <see cref="Message"/>;
/// <see cref="Metadata"/> is diagnostic and deliberately excluded from equality.
/// </summary>
public readonly partial struct Error : 
    IError, IEquatable<Error>
{
    #region Constructors

    /// <summary>
    /// Initializes a new error with the specified code, message, and type.
    /// </summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The error message.</param>
    /// <param name="type">The error type.</param>
    private Error(string code, string message, ErrorType type)
    {
        ErrorGuard.TypeValid((int)type);
        ErrorGuard.CodeValid(code);
        ErrorGuard.MessageValid(message);

        Code = code;
        Message = message;
        Type = type;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the classification of the error.
    /// </summary>
    public ErrorType Type { get; private init; }

    /// <summary>
    /// Gets the machine-readable error code (lowercase dot-separated segments).
    /// </summary>
    public string Code { get; private init; }

    /// <summary>
    /// Gets the human-readable error message.
    /// </summary>
    public string Message { get; private init; }

    /// <summary>
    /// Gets diagnostic metadata associated with the error.
    /// </summary>
    public DefaultMetadata Metadata { get; private init; } = DefaultMetadata.Empty();

    IMetadataCollection IHasMetadata.Metadata => Metadata;

    #endregion

    #region Factory

    /// <summary>
    /// Creates an error with the specified code, message, and type.
    /// </summary>
    /// <param name="code">The error code (default: "error.default").</param>
    /// <param name="message">The error message (default: "An unexpected error occurred.").</param>
    /// <param name="type">The error type (default: Unexpected).</param>
    /// <returns>A new error instance.</returns>
    public static Error Create(
        string code = ErrorConstant.Default.Code,
        string message = ErrorConstant.Default.Message,
        ErrorType type = ErrorConstant.Default.Type)
        => new(code, message, type);

    #region By Types

    /// <summary>
    /// Creates an unexpected error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>An unexpected error.</returns>
    public static Error Unexpected(
        string code = ErrorConstant.Default.Unexpected.Code,
        string message = ErrorConstant.Default.Unexpected.Message)
        => Create(code, message, ErrorConstant.Default.Unexpected.Type);

    /// <summary>
    /// Creates a validation error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A validation error.</returns>
    public static Error Validation(
        string code = ErrorConstant.Default.Validation.Code,
        string message = ErrorConstant.Default.Validation.Message)
        => Create(code, message, ErrorConstant.Default.Validation.Type);

    /// <summary>
    /// Creates a not-found error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A not-found error.</returns>
    public static Error NotFound(
        string code = ErrorConstant.Default.NotFound.Code,
        string message = ErrorConstant.Default.NotFound.Message)
        => Create(code, message, ErrorConstant.Default.NotFound.Type);

    /// <summary>
    /// Creates a conflict error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A conflict error.</returns>
    public static Error Conflict(
        string code = ErrorConstant.Default.Conflict.Code,
        string message = ErrorConstant.Default.Conflict.Message)
        => Create(code, message, ErrorConstant.Default.Conflict.Type);

    /// <summary>
    /// Creates an unauthorized error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>An unauthorized error.</returns>
    public static Error Unauthorized(
        string code = ErrorConstant.Default.Unauthorized.Code,
        string message = ErrorConstant.Default.Unauthorized.Message)
        => Create(code, message, ErrorConstant.Default.Unauthorized.Type);

    /// <summary>
    /// Creates a forbidden error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A forbidden error.</returns>
    public static Error Forbidden(
        string code = ErrorConstant.Default.Forbidden.Code,
        string message = ErrorConstant.Default.Forbidden.Message)
        => Create(code, message, ErrorConstant.Default.Forbidden.Type);

    /// <summary>
    /// Creates a business rule violation error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A business rule error.</returns>
    public static Error BusinessRule(
        string code = ErrorConstant.Default.BusinessRule.Code,
        string message = ErrorConstant.Default.BusinessRule.Message)
        => Create(code, message, ErrorConstant.Default.BusinessRule.Type);

    /// <summary>
    /// Creates a dependency error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A dependency error.</returns>
    public static Error Dependency(
        string code = ErrorConstant.Default.Dependency.Code,
        string message = ErrorConstant.Default.Dependency.Message)
        => Create(code, message, ErrorConstant.Default.Dependency.Type);

    /// <summary>
    /// Creates a timeout error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A timeout error.</returns>
    public static Error Timeout(
        string code = ErrorConstant.Default.Timeout.Code,
        string message = ErrorConstant.Default.Timeout.Message)
        => Create(code, message, ErrorConstant.Default.Timeout.Type);

    /// <summary>
    /// Creates a rate limited error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A rate limited error.</returns>
    public static Error RateLimited(
        string code = ErrorConstant.Default.RateLimited.Code,
        string message = ErrorConstant.Default.RateLimited.Message)
        => Create(code, message, ErrorConstant.Default.RateLimited.Type);

    /// <summary>
    /// Creates a cancelled error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A cancelled error.</returns>
    public static Error Cancelled(
        string code = ErrorConstant.Default.Cancelled.Code,
        string message = ErrorConstant.Default.Cancelled.Message)
        => Create(code, message, ErrorConstant.Default.Cancelled.Type);

    /// <summary>
    /// Creates a not supported error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>A not supported error.</returns>
    public static Error NotSupported(
        string code = ErrorConstant.Default.NotSupported.Code,
        string message = ErrorConstant.Default.NotSupported.Message)
        => Create(code, message, ErrorConstant.Default.NotSupported.Type);

    /// <summary>
    /// Creates an invalid state error.
    /// </summary>
    /// <param name="code">Optional code override.</param>
    /// <param name="message">Optional message override.</param>
    /// <returns>An invalid state error.</returns>
    public static Error InvalidState(
        string code = ErrorConstant.Default.InvalidState.Code,
        string message = ErrorConstant.Default.InvalidState.Message)
        => Create(code, message, ErrorConstant.Default.InvalidState.Type);

    #endregion

    #endregion

    #region Equality

    /// <summary>
    /// Determines whether the specified error is equal to the current error.
    /// </summary>
    /// <param name="other">The error to compare with.</param>
    /// <returns>True if the errors are equal; otherwise false.</returns>
    public bool Equals(Error other)
        => Type == other.Type
        && string.Equals(Code, other.Code, StringComparison.Ordinal)
        && string.Equals(Message, other.Message, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether the specified object is equal to the current error.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns>True if the objects are equal; otherwise false.</returns>
    public override bool Equals(object? obj)
        => obj is Error other && Equals(other);

    /// <summary>
    /// Returns the hash code for this error.
    /// </summary>
    /// <returns>A hash code for the current error.</returns>
    public override int GetHashCode()
        => HashCode.Combine(Type, Code, Message);

    /// <summary>
    /// Determines whether two errors are equal.
    /// </summary>
    public static bool operator ==(Error left, Error right) => left.Equals(right);

    /// <summary>
    /// Determines whether two errors are not equal.
    /// </summary>
    public static bool operator !=(Error left, Error right) => !left.Equals(right);

    #endregion

    #region Conversions

    /// <summary>
    /// Returns a string representation of the error.
    /// </summary>
    /// <returns>A string containing the code, message, and type.</returns>
    public override string ToString()
        => $"Error: Code={Code}, Message={Message}, Type={Type}";

    /// <summary>
    /// Converts the error to an exception.
    /// </summary>
    /// <returns>An exception with the error's string representation.</returns>
    public Exception ToException() => new(ToString());

    #endregion

    #region Methods

    #region Overrides

    /// <summary>
    /// Returns a new error with the specified code.
    /// </summary>
    /// <param name="code">The new error code.</param>
    /// <returns>A new error with the updated code.</returns>
    public Error WithCode(string code)
    {
        ErrorGuard.CodeValid(code);
        return this with { Code = code };
    }

    /// <summary>
    /// Returns a new error with the specified message.
    /// </summary>
    /// <param name="message">The new error message.</param>
    /// <returns>A new error with the updated message.</returns>
    public Error WithMessage(string message)
    {
        ErrorGuard.MessageValid(message);
        return this with { Message = message };
    }

    /// <summary>
    /// Returns a new error with the specified type.
    /// </summary>
    /// <param name="type">The new error type.</param>
    /// <returns>A new error with the updated type.</returns>
    public Error WithType(ErrorType type)
    {
        ErrorGuard.TypeValid((int)type);
        return this with { Type = type };
    }

    #endregion

    #region Metadata

    /// <summary>
    /// Returns a new error with the specified metadata key and value.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    /// <returns>A new error with the added metadata.</returns>
    public Error WithMetadata(string key, object value)
    {
        var metadata = Metadata is { Count: > 0 }
            ? DefaultMetadata.From(Metadata)
            : DefaultMetadata.Empty();

        metadata.WithMetadata(key, value);
        return this with { Metadata = metadata };
    }

    private bool TryGetMetadata<T>(string key, out T? value)
    {
        if (Metadata is null)
        {
            value = default;
            return false;
        }

        return Metadata.TryGetMetadata(key, out value);
    }

    #region Well-known metadata

    /// <summary>
    /// Returns a new error with a trace ID.
    /// </summary>
    /// <param name="traceId">The trace identifier.</param>
    /// <returns>A new error with the trace ID metadata.</returns>
    public Error WithTraceId(Guid traceId)
        => WithMetadata(ErrorConstant.Metadata.TraceId, traceId);

    /// <summary>
    /// Gets the trace ID from the error metadata.
    /// </summary>
    /// <returns>The trace ID if present; otherwise null.</returns>
    public Guid? GetTraceId()
    {
        if (TryGetMetadata<Guid>(ErrorConstant.Metadata.TraceId, out var traceId))
            return traceId;

        if (TryGetMetadata<string>(ErrorConstant.Metadata.TraceId, out var text)
            && Guid.TryParse(text, out var parsed))
            return parsed;

        return null;
    }

    /// <summary>
    /// Returns a new error with a timestamp.
    /// </summary>
    /// <param name="timestamp">The timestamp.</param>
    /// <returns>A new error with the timestamp metadata.</returns>
    public Error WithTimestamp(DateTimeOffset timestamp)
        => WithMetadata(ErrorConstant.Metadata.Timestamp, timestamp);

    /// <summary>
    /// Gets the timestamp from the error metadata.
    /// </summary>
    /// <returns>The timestamp if present; otherwise null.</returns>
    public DateTimeOffset? GetTimestamp()
        => TryGetMetadata<DateTimeOffset>(ErrorConstant.Metadata.Timestamp, out var timestamp)
            ? timestamp
            : null;

    /// <summary>
    /// Returns a new error with a resource identifier.
    /// </summary>
    /// <param name="resource">The resource identifier.</param>
    /// <returns>A new error with the resource metadata.</returns>
    public Error WithResource(string resource)
        => WithMetadata(ErrorConstant.Metadata.Resource, resource);

    /// <summary>
    /// Gets the resource identifier from the error metadata.
    /// </summary>
    /// <returns>The resource identifier if present; otherwise null.</returns>
    public string? GetResource()
        => TryGetMetadata<string>(ErrorConstant.Metadata.Resource, out var resource)
            ? resource
            : null;

    /// <summary>
    /// Returns a new error with a field identifier.
    /// </summary>
    /// <param name="field">The field identifier.</param>
    /// <returns>A new error with the field metadata.</returns>
    public Error WithField(string field)
        => WithMetadata(ErrorConstant.Metadata.Field, field);

    /// <summary>
    /// Gets the field identifier from the error metadata.
    /// </summary>
    /// <returns>The field identifier if present; otherwise null.</returns>
    public string? GetField()
    {
        if (TryGetMetadata<string>(ErrorConstant.Metadata.Field, out var field)
            && !string.IsNullOrEmpty(field))
            return field;

        return null;
    }

    /// <summary>
    /// Returns a new error with an attempt number.
    /// </summary>
    /// <param name="attempt">The attempt number.</param>
    /// <returns>A new error with the attempt metadata.</returns>
    public Error WithAttempt(int attempt)
        => WithMetadata(ErrorConstant.Metadata.Attempt, attempt);

    /// <summary>
    /// Gets the attempt number from the error metadata.
    /// </summary>
    /// <returns>The attempt number if present; otherwise null.</returns>
    public int? GetAttempt()
        => TryGetMetadata<int>(ErrorConstant.Metadata.Attempt, out var attempt)
            ? attempt
            : null;

    /// <summary>
    /// Returns a new error with an exception type.
    /// </summary>
    /// <param name="exceptionType">The exception type.</param>
    /// <returns>A new error with the exception type metadata.</returns>
    public Error WithExceptionType(Type exceptionType)
        => WithMetadata(ErrorConstant.Metadata.ExceptionType, exceptionType);

    /// <summary>
    /// Gets the exception type from the error metadata.
    /// </summary>
    /// <returns>The exception type if present; otherwise null.</returns>
    public Type? GetExceptionType()
        => TryGetMetadata<Type>(ErrorConstant.Metadata.ExceptionType, out var exceptionType)
            ? exceptionType
            : null;

    /// <summary>
    /// Returns a new error with an exception message.
    /// </summary>
    /// <param name="exceptionMessage">The exception message.</param>
    /// <returns>A new error with the exception message metadata.</returns>
    public Error WithExceptionMessage(string exceptionMessage)
        => WithMetadata(ErrorConstant.Metadata.ExceptionMessage, exceptionMessage);

    /// <summary>
    /// Gets the exception message from the error metadata.
    /// </summary>
    /// <returns>The exception message if present; otherwise null.</returns>
    public string? GetExceptionMessage()
    {
        if (TryGetMetadata<string>(ErrorConstant.Metadata.ExceptionMessage, out var exceptionMessage)
            && !string.IsNullOrEmpty(exceptionMessage))
            return exceptionMessage;

        return null;
    }

    /// <summary>
    /// Returns a new error with exception details from the specified exception.
    /// </summary>
    /// <param name="exception">The exception to extract details from.</param>
    /// <returns>A new error with exception metadata.</returns>
    public Error WithException(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var error = WithExceptionType(exception.GetType())
            .WithExceptionMessage(exception.Message);

        if (exception.InnerException is not null)
            error = error.WithMetadata(ErrorConstant.Metadata.InnerException, exception.InnerException);

        return error;
    }

    /// <summary>
    /// Gets the inner exception from the error metadata.
    /// </summary>
    /// <returns>The inner exception if present; otherwise null.</returns>
    public Exception? GetInnerException()
        => TryGetMetadata<Exception>(ErrorConstant.Metadata.InnerException, out var innerException)
            ? innerException
            : null;

    #endregion

    #endregion

    #endregion
}