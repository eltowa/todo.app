namespace BuildingBlock.Functional.Results;

/// <summary>
/// Constant error definitions used by Result operations.
/// </summary>
public static class ResultConstant
{
    #region Constants

    /// <summary>
    /// Constraint-related error constants.
    /// </summary>
    public static class Constraints
    {
        /// <summary>
        /// Value-related constraint errors.
        /// </summary>
        public static class Value
        {
            /// <summary>
            /// Error when a value is required but the result is a failure.
            /// </summary>
            public static readonly Error Required = Error.Validation(
                code: "result.value.required",
                message: "Value is required");

            /// <summary>
            /// Error when attempting to access a value from a failed result.
            /// </summary>
            public static readonly Error Invalid = Error.Validation(
                code: "result.value.invalid",
                message: "A failed result does not contain a value. Inspect Errors or use Match.");
        }

        /// <summary>
        /// Errors-related constraint errors.
        /// </summary>
        public static class Errors
        {
            /// <summary>
            /// Error when errors are required but not provided.
            /// </summary>
            public static readonly Error Required = Error.Validation(
                code: "result.errors.required",
                message: "Errors are required");

            /// <summary>
            /// Error when a failure result has no errors.
            /// </summary>
            public static readonly Error Empty = Error.Validation(
                code: "result.errors.empty",
                message: "A failure result must contain at least one error.");

            /// <summary>
            /// Error when a failure result contains a null error.
            /// </summary>
            public static readonly Error ContainsNull = Error.Validation(
                code: "result.errors.contains_null",
                message: "A failure result cannot contain a null error.");
        }

        /// <summary>
        /// Filter-related constraint errors.
        /// </summary>
        public static class Filter
        {
            /// <summary>
            /// Error when a filter predicate is not satisfied.
            /// </summary>
            public static readonly Error Unsatisfied = Error.Validation(
                code: "result.filter.unsatisfied",
                message: "The value did not satisfy the filter predicate.");
        }

        /// <summary>
        /// Parameter-related constraint errors.
        /// </summary>
        public static class Parameter
        {
            /// <summary>
            /// Error when a required parameter is null.
            /// </summary>
            public static readonly Error Required = Error.Validation(
                code: "result.parameter.required",
                message: "A required parameter was null.");
        }
    }
    #endregion
}