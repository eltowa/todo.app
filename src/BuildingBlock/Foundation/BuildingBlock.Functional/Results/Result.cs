namespace BuildingBlock.Functional.Results;

/// <summary>
/// Immutable Result implementation representing the outcome of an operation that can succeed with a value or fail with errors.
/// The class is partial so each functional concern can be implemented in its own source file.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public partial class Result<T> :
    IResultMonad<T>,
    IResultFactory<Result<T>, T>
{
    private readonly T? _value;

    /// <summary>
    /// Initializes a new successful result with the specified value.
    /// </summary>
    /// <param name="value">The successful value.</param>
    private Result(T value)
    {
        _value = value;
        IsSuccess = true;
        Errors = Array.Empty<Error>();
    }

    /// <summary>
    /// Initializes a new failed result with the specified errors.
    /// </summary>
    /// <param name="errors">The collection of errors that caused the failure.</param>
    private Result(IEnumerable<Error> errors)
    {
        ResultGuard.ErrorsValid(errors);

        _value = default;
        IsSuccess = false;
        Errors = Array.AsReadOnly(errors.ToArray());
    }

    /// <summary>
    /// Gets a value indicating whether the operation completed successfully.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the collection of errors when the operation failed.
    /// Returns an empty collection when the operation succeeded.
    /// </summary>
    public IReadOnlyList<Error> Errors { get; }

    /// <summary>
    /// Gets the successful value.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the result is a failure and has no value.</exception>
    /// <returns>The successful value.</returns>
    public T Value
    {
        get
        {
            ResultGuard.ValueAccessible(IsSuccess);

            return _value!;
        }
    }
}