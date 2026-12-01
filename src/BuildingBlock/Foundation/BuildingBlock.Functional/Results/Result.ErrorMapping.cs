namespace BuildingBlock.Functional.Results;

/// <summary>
/// Transforms failure errors without changing success values.
/// </summary>
/// <typeparam name="T">The type of the successful value.</typeparam>
public interface IResultErrorMapping<T> : IResult<T>
{
    /// <summary>
    /// Transforms each error in the failure result using the provided mapper function.
    /// </summary>
    /// <param name="mapper">A function to transform each error.</param>
    /// <returns>The original result on success; otherwise a failure with mapped errors.</returns>
    Result<T> MapError(Func<Error, Error> mapper);
}

public partial class Result<T>
{
    /// <summary>
    /// Transforms each error in the failure result using the provided mapper function.
    /// </summary>
    /// <param name="mapper">A function to transform each error.</param>
    /// <returns>The original result on success; otherwise a failure with mapped errors.</returns>
    public Result<T> MapError(Func<Error, Error> mapper)
    {
        ResultGuard.ParameterRequired(mapper, nameof(mapper));

        if (IsSuccess)
            return this;

        var mappedErrors = Errors.Select(mapper).ToArray();
        return Failure(mappedErrors);
    }
}